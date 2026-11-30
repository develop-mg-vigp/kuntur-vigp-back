using System.Collections.Generic;
using WSPlataforma.DA;
using WSPlataforma.Entities.CobranzasModel;
using WSPlataforma.Entities.PolicyModel.ViewModel;

namespace WSPlataforma.Core
{
    public class CobranzasCORE
    {
        CobranzasDA cobranzasDA = new CobranzasDA();

        public List<TypeRiskBM> GetTypeRisk()
        {
            return cobranzasDA.getTypeRisk();
        }
        public List<TypeRestricBM> GetTypeRestric()
        {
            return cobranzasDA.getTypeRestric();
        }
        public List<EntityPolicyCreditBM> getCreditPoliciesList(ParamsCreditPoliciesBM param)
        {
            return cobranzasDA.getCreditPoliciesList(param);
        }
        public ResponseVM InsertCreditPolicies(EntityPolicyCreditBM entitie)
        {
            return cobranzasDA.InsertCreditPolicies(entitie);
        }
        public List<EntityPaymentClientStatusBM> getStatusClientList(ParamsPaymentClientStatus param)
        {
            return cobranzasDA.getStatusClientList(param);
        }

        public List<EntityPaymentClientInfoBM> getClientInfoList(ParamsPaymentClientInfo param)
        {
            return cobranzasDA.getClientInfoList(param);
        }
        public List<EntityPrivilegiosClientBM> getClientPrivilegiosList(ParamsPaymentClientStatus param)
        {
            return cobranzasDA.getClientPrivilegiosList(param);
        }

        public ResponseVM InsertClientRestric(ParamsPaymentClientStatus entitie)
        {
            return cobranzasDA.InsertClientRestric(entitie);
        }

        public EntityValidateLock ValidateLock(ParamsValidateLock param)
        {
            return cobranzasDA.ValidateLock(param);
        }

        public EntityValidateDebt ValidateDebt(ParamsValidateDebt param)
        {
            TransactionResponseDebt ValTransacDebt = cobranzasDA.ValidateNewFlow(param);
            EntityValidateDebt result = new EntityValidateDebt();
            if (ValTransacDebt.isSkipValidation == 0)
            {
                param.transactionCode = param.transactionCode == 4 ? 3 : param.transactionCode;
                if (param.profileCode != 134 || param.branchCode == 77)
                {
                    result = cobranzasDA.ValidateDebt(param, ValTransacDebt);
                }
                else
                {
                    result = cobranzasDA.ValidateDebtExterno(param, ValTransacDebt);
                }
            }
            else
            {
                result.observation = "Flujo de validación saltado";
            }

            return result;
        }

        public ResponseAccountStatusVM generateAccountStatus(ParamsGenerateAccountStatus param)
        {
            return cobranzasDA.generateAccountStatus(param);
        }
        public ResponseAccountStatusVM GetTramaMovimiento(ParamsMovimientoVL param)
        {
            ExcelGenerate exceDA = new ExcelGenerate();

            return exceDA.GetTramaMovimiento(param);
        }

        public ResponseAccountStatusVM GeneratesSlipCCE(ParamsValidateDebt param)
        {
            ResponseAccountStatusVM response = new ResponseAccountStatusVM();
            EntityValidateDebt validate = cobranzasDA.ValidateDebtCot(param);

            if (validate.lockMark != 0)
            {
                response = cobranzasDA.generateAccountStatus(new ParamsGenerateAccountStatus
                {
                    branchCode = validate.idbranch,
                    clientCode = validate.idclient,
                    documentCode = 27,
                    productCode = validate.idproduct
                });

                response.indEECC = 1;
            }
            return response;
        }
        public EntityValidateDebt ValidateDebtPolicy(ParamsValidateDebt param)
        {
            return cobranzasDA.ValidateDebtPolicy(param);
        }

        public List<EntityReceiptBill> getReceiptBill(ParamsBill param)
        {
            return cobranzasDA.getReceiptBill(param);
        }

        public ResponseVM InsertRebill(ParamsRebill entitie)
        {
            return cobranzasDA.InsertRebill(entitie);
        }

        public ResponseAccountStatusVM GetTramaEndoso(ParamsMovimientoVL param)
        {
            ExcelGenerate exceDA = new ExcelGenerate();

            return exceDA.GetTramaEndoso(param);
        }

        public ResponseAccountStatusVM GetTramaCover(ParamsMovimientoVL param)
        {
            ExcelGenerate exceDA = new ExcelGenerate();

            return exceDA.GetTramaCover(param);
        }
    }
}
