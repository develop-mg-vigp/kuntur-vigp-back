using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Serilog;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using WSPlataforma.Others.ErrorHandling;
using WSPlataforma.Util;
using WSPlataforma.Util.Services;

namespace WSPlataforma
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Mostrar errores criptográficos completos en logs de depuración
            Microsoft.IdentityModel.Logging.IdentityModelEventSource.ShowPII = true;

            // [MIGRACIÓN VIGP] Misma cultura que el legado (Web.config: <globalization uiCulture="es" culture="es-MX" />).
            // El código migrado usa Convert.ToDateTime / ToString sin cultura y el front manda fechas "dd/MM/yyyy":
            // con la cultura del equipo (p. ej. en-US) "05/12/2026" se leería como 12 de mayo.
            var legacyCulture = new System.Globalization.CultureInfo("es-MX");
            System.Globalization.CultureInfo.DefaultThreadCurrentCulture = legacyCulture;
            System.Globalization.CultureInfo.DefaultThreadCurrentUICulture = new System.Globalization.CultureInfo("es");
            System.Globalization.CultureInfo.CurrentCulture = legacyCulture;
            System.Globalization.CultureInfo.CurrentUICulture = new System.Globalization.CultureInfo("es");

            try
            {
                Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
                var builder = WebApplication.CreateBuilder(args);

                builder.Host.UseSerilog();
                AppConfigHelper.Configuration = builder.Configuration;
                SerilogSetup.Configure();

                builder.Services.AddHttpContextAccessor();

                // 1. Registro de Servicios (UNA SOLA VEZ)
                builder.Services.AddWebApiServices();
                builder.Services.AddVidaInversionModule();

                // ====================================================================
                // CONFIGURACIÓN DE LLAVES DE FIRMA JWT (Soporte Dual + Fábrica Permisiva)
                // ====================================================================
                var keyConfig = (builder.Configuration["AppSettings:Secret"] ?? ELog.obtainConfig("Secret"))?.Trim();

                var relaxedCryptoFactory = new RelaxedCryptoProviderFactory();

                var primaryKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("God is true and live"))
                {
                    CryptoProviderFactory = relaxedCryptoFactory
                };

                var signingKeys = new List<SecurityKey> { primaryKey };

                if (!string.IsNullOrWhiteSpace(keyConfig) && keyConfig != "God is true and live")
                {
                    var secondaryKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyConfig))
                    {
                        CryptoProviderFactory = relaxedCryptoFactory
                    };
                    signingKeys.Add(secondaryKey);
                }

                builder.Services.AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                })
                .AddJwtBearer(options =>
                {
                    options.UseSecurityTokenValidators = true;

                    options.MapInboundClaims = false;
                    options.RequireHttpsMetadata = false;
                    options.SaveToken = true;
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.FromMinutes(5),
                        ValidIssuer = "https://plataformadigital.protectasecurity.pe/",
                        ValidAudience = "https://plataformadigital.protectasecurity.pe/",
                        CryptoProviderFactory = relaxedCryptoFactory,
                        IssuerSigningKey = primaryKey,
                        IssuerSigningKeys = signingKeys
                    };

                    options.Events = new JwtBearerEvents
                    {
                        OnAuthenticationFailed = context =>
                        {
                            Log.Error("Fallo de autenticación JWT: {Type} - {Msg}",
                                      context.Exception.GetType().Name,
                                      context.Exception.Message);
                            return Task.CompletedTask;
                        }
                    };
                });

                builder.Services.AddSingleton<IBackgroundTaskQueue>(new BackgroundTaskQueue(capacity: 500));
                builder.Services.AddHostedService<QueuedHostedService>();

                // 3. Swagger
                builder.Services.AddEndpointsApiExplorer();
                builder.Services.AddSwaggerGen(c =>
                {
                    c.CustomSchemaIds(type => type.FullName);
                    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                    {
                        Description = "Autenticación JWT usando el esquema Bearer. Ejemplo: 'Bearer {token}'",
                        Name = "Authorization",
                        In = ParameterLocation.Header,
                        Type = SecuritySchemeType.ApiKey,
                        Scheme = "Bearer"
                    });
                    c.AddSecurityRequirement(document => new OpenApiSecurityRequirement
                    {
                        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
                    });
                });

                var app = builder.Build();

                if (!app.Environment.IsProduction())
                {
                    app.UseSwagger();
                    app.UseSwaggerUI(c =>
                    {
                        c.SwaggerEndpoint("/swagger/v1/swagger.json", "WSPlataforma v1");
                    });
                }

                // 4. Pipeline
                app.UseWebApiPipeline();
                app.Run();
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "La aplicación falló durante el inicio.");
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }
    }


    // ====================================================================
    // UTILIDAD DE CADENAS DE CONEXIÓN MIGRADA DE GLOBAL.ASAX
    // ====================================================================
    public static class OracleDbHelper
    {
        public static string GetDecryptedConnectionString(string settingName, string rawConnectionString)
        {
            var builder = new Oracle.ManagedDataAccess.Client.OracleConnectionStringBuilder(rawConnectionString);

            if (settingName == "cnxStringOracle")
                builder.Password = DecryptPwd("3C1BFAAE9DDF69DD70F1071BB4FB652E18EBD012C6B53E41F507D2CF870A6D16");
            else if (settingName == "cnxStringOracleNOCORE")
                builder.Password = DecryptPwd("4AFD74B6AA52CD3E02B45018A22A2CCA");
            else if (settingName == "cnxStringOracleTIMEP")
                builder.Password = DecryptPwd("4AFD74B6AA52CD3E02B45018A22A2CCA");
            else if (settingName == "cnxStringOracleOnlineDB")
                builder.Password = DecryptPwd("9B05617C3AA038FB756DE3603CB7744EBABB92081F50D1685190DA8975602188");
            else if (settingName == "cnxStringOracleRENTAS")
                builder.Password = DecryptPwd("B29C2B15BD71845496DB54A9269A436C06E630A55050610770DF9D84DCF64C06");
            else if (settingName == "cnxStringOracleINMOB")
                builder.Password = DecryptPwd("2CEBB605813437BBA981597D59624EE7");
            else if (settingName == "cnxStringOracleINMOB_OI")
                builder.Password = DecryptPwd("2CEBB605813437BBA981597D59624EE7");

            return builder.ToString();
        }

        private static byte[] HexStringToByteArray(string hex)
        {
            if (hex.Length % 2 != 0)
                throw new ArgumentException("Hex inválido");

            byte[] bytes = new byte[hex.Length / 2];
            for (int i = 0; i < hex.Length; i += 2)
            {
                bytes[i / 2] = Convert.ToByte(hex.Substring(i, 2), 16);
            }
            return bytes;
        }

        private static string DecryptPwd(string password)
        {
            byte[] encryptedData = HexStringToByteArray(password);
            byte[] key = Encoding.ASCII.GetBytes("12345678901234567890123456789012");
            byte[] iv = new byte[16];

            using (Aes aes = Aes.Create())
            {
                aes.KeySize = 256;
                aes.BlockSize = 128;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;
                aes.Key = key;
                aes.IV = iv;

                using (ICryptoTransform decryptor = aes.CreateDecryptor())
                {
                    byte[] decryptedBytes = decryptor.TransformFinalBlock(encryptedData, 0, encryptedData.Length);
                    return Encoding.UTF8.GetString(decryptedBytes);
                }
            }
        }
    }

    // ====================================================================
    // COMPATIBILIDAD CRIPTOGRÁFICA PARA LLAVES DE 160 BITS (.NET 4.5.1)
    // ====================================================================
    public class RelaxedCryptoProviderFactory : CryptoProviderFactory
    {
        public override KeyedHashAlgorithm CreateKeyedHashAlgorithm(byte[] keyBytes, string algorithm)
        {
            if (string.Equals(algorithm, SecurityAlgorithms.HmacSha256, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(algorithm, "HS256", StringComparison.OrdinalIgnoreCase))
            {
                return new HMACSHA256(keyBytes);
            }

            return base.CreateKeyedHashAlgorithm(keyBytes, algorithm);
        }

        public override SignatureProvider CreateForVerifying(SecurityKey key, string algorithm)
        {
            if (key is SymmetricSecurityKey symKey &&
                (string.Equals(algorithm, SecurityAlgorithms.HmacSha256, StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(algorithm, "HS256", StringComparison.OrdinalIgnoreCase)))
            {
                return new RelaxedSymmetricSignatureProvider(symKey, algorithm);
            }

            return base.CreateForVerifying(key, algorithm);
        }
    }

    public class RelaxedSymmetricSignatureProvider : SignatureProvider
    {
        private readonly byte[] _keyBytes;

        public RelaxedSymmetricSignatureProvider(SymmetricSecurityKey key, string algorithm)
            : base(key, algorithm)
        {
            _keyBytes = key.Key;
        }

        public override bool Verify(byte[] input, byte[] signature)
        {
            using var hmac = new HMACSHA256(_keyBytes);
            byte[] computedHash = hmac.ComputeHash(input);
            return CryptographicOperations.FixedTimeEquals(computedHash, signature);
        }

        public override byte[] Sign(byte[] input)
        {
            using var hmac = new HMACSHA256(_keyBytes);
            return hmac.ComputeHash(input);
        }

        protected override void Dispose(bool disposing) { }
    }
}