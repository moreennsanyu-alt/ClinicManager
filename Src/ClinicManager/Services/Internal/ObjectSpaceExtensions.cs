using System.Collections;
using System.Diagnostics;
using System.Linq.Expressions;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Security;
using DevExpress.ExpressApp.Updating;
using DevExpress.Persistent.BaseImpl;
using static DevExpress.ExpressApp.Security.SecurityOperations;
using static DevExpress.ExpressApp.SystemModule.CurrentUserIdOperator;
using static DevExpress.Persistent.Base.SecurityPermissionState;

namespace ClinicManager.Services.Internal;

public static class ObjectSpaceExtensions {
    extension(IObjectSpace objectSpace) {
        public T EnsureObject<T>(
            Expression<Func<T, bool>> criteriaExpression = null,
            Action<T> initialize = null,
            Action<T> update = null,
            bool inTransaction = false) where T : class {
            var o = objectSpace.FirstOrDefault(criteriaExpression ?? (arg => true), inTransaction);
            if (o != null) {
                update?.Invoke(o);
                return o;
            }
            var ensureObject = objectSpace.CreateObject<T>();
            initialize?.Invoke(ensureObject);
            update?.Invoke(ensureObject);
            return ensureObject;
        }
    }
}
