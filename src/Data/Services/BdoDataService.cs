using BindOpen.Data;
using BindOpen.Logging;
using System;
using System.Transactions;

namespace BindOpen.Data.Services
{
    /// <summary>
    /// 
    /// </summary>
    public class BdoDataService : BdoObject, IBdoDataService
    {
        /// <summary>
        /// Executes the specified action within a transaction scope.
        /// </summary>
        /// <param name="scope">The transaction scope to use, or null to create a new one.</param>
        /// <param name="action">The action to execute within the scope.</param>
        /// <param name="successStatus">The status to set on the result item when the action succeeds.</param>
        /// <param name="log">The log object to consider, if any.</param>
        /// <returns>Returns the result item of the execution.</returns>
        public IResultItem ExecuteScoped(
            TransactionScope scope,
            Action<TransactionScope, IResultItem> action,
            ResourceStatus successStatus,
            IBdoLog log = null)
        {
            var result = BdoData.NewResultItem();

            var newlyScoped = scope == null;
            if (newlyScoped) scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            try
            {
                action?.Invoke(scope, result);

                if (result?.Status != ResourceStatus.None)
                {
                    if (newlyScoped)
                    {
                        scope?.Complete();
                    }

                    result.Status = successStatus;
                }
            }
            catch (Exception ex)
            {
                log?.AddException(ex);
                scope?.Dispose();
            }
            finally
            {
                if (newlyScoped)
                {
                    scope?.Dispose();
                }
            }

            return result;
        }
    }
}