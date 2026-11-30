using WSPlataforma.DA;
using WSPlataforma.Entities.AuthorizationModel.BindingModel;
using WSPlataforma.Entities.AuthorizationModel.ViewModel;

namespace WSPlataforma.Core
{
    public class AuthorizationCORE
    {
        private readonly AuthorizationDA _authorizationDA = new AuthorizationDA();

        public PermissionCheckVM CheckUserPermission(PermissionCheckBM data)
        {
            return _authorizationDA.CheckUserPermission(data);
        }
    }
}
