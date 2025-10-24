using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace XtreamDataAccess
{
    public class SMSDA : XtreamConectionString
    {
        public DataSet GetPendingSMS()
        {
            object[] parameterValues = null;
            return SqlHelper.ExecuteDataset(getConnetctionString, "SELECT_PENDING_SMS", parameterValues);
        }
        public DataSet UpdateSMSStatus(Int32 INBOX_ID, Int32 STD_ID, Int32 MESSAGE_STATUS_FLG)
        {
            object[] parameterValues = { INBOX_ID, STD_ID, MESSAGE_STATUS_FLG };
            return SqlHelper.ExecuteDataset(getConnetctionString, "UPDATE_SMS_STATUS", parameterValues);
        }
        public DataSet getSMSQuque()
        {
            object[] parameterValues = null;
            return SqlHelper.ExecuteDataset(getConnetctionString, "SELECT_SMS_QUQUE", parameterValues);
        }
        public int DeletePendingMessages()
        {
            object[] parameterValues = null ;
            return SqlHelper.ExecuteNonQuery(getConnetctionString, "DELETE_PENDING_SMS", parameterValues);
        }
        public DataSet GetPendingSMSForDelete()
        {
            object[] parameterValues = null;
            return SqlHelper.ExecuteDataset(getConnetctionString, "SELECT_PENDING_SMS_FOR_DELETE", parameterValues);
        }
        public DataSet GetFailedSMS()
        {
            object[] parameterValues = null;
            return SqlHelper.ExecuteDataset(getConnetctionString, "SELECT_FAILED_SMS", parameterValues);
        }
        public int UpdateDeathSMS()
        {
            object[] parameterValues = null;
            return SqlHelper.ExecuteNonQuery(getConnetctionString, "UPDATE_DEATH_SMS", parameterValues);
        }  
        public void DeletePendingSMSForDelete(DataTable PendingListSMS)
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(getConnetctionString))
                {
                    cn.Open();
                    SqlTransaction trn = cn.BeginTransaction(IsolationLevel.Snapshot);
                    try
                    {
                        SqlCommand cmdBulk = new SqlCommand();
                        cmdBulk.CommandType = CommandType.StoredProcedure;
                        cmdBulk.CommandText = "DELETE_PENDING_SMS_FOR_DELETE";
                        cmdBulk.Parameters.Add(new System.Data.SqlClient.SqlParameter("@SMSPrimaryKey", PendingListSMS));
                        cmdBulk.Connection = trn.Connection;
                        cmdBulk.Transaction = trn;
                        cmdBulk.ExecuteNonQuery();
                        cmdBulk.Dispose();
                        trn.Commit();
                        trn.Dispose();
                    }
                    catch
                    {
                        trn.Rollback();
                        throw;
                    }
                    finally
                    {
                        trn.Dispose();
                    }
                }
            }
            catch
            {
                throw;
            }
        }

        public void ResendFaliedSMS(DataTable PendingListSMS)
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(getConnetctionString))
                {
                    cn.Open();
                    SqlTransaction trn = cn.BeginTransaction(IsolationLevel.Snapshot);
                    try
                    {
                        SqlCommand cmdBulk = new SqlCommand();
                        cmdBulk.CommandType = CommandType.StoredProcedure;
                        cmdBulk.CommandText = "RESEND_FAILED_SMS";
                        cmdBulk.Parameters.Add(new System.Data.SqlClient.SqlParameter("@SMSPrimaryKey", PendingListSMS));
                        cmdBulk.Connection = trn.Connection;
                        cmdBulk.Transaction = trn;
                        cmdBulk.ExecuteNonQuery();
                        cmdBulk.Dispose();
                        trn.Commit();
                        trn.Dispose();
                    }
                    catch
                    {
                        trn.Rollback();
                        throw;
                    }
                    finally
                    {
                        trn.Dispose();
                    }
                }
            }
            catch
            {
                throw;
            }
        }

        public void DeleteFaliedSMS(DataTable PendingListSMS)
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(getConnetctionString))
                {
                    cn.Open();
                    SqlTransaction trn = cn.BeginTransaction(IsolationLevel.Snapshot);
                    try
                    {
                        SqlCommand cmdBulk = new SqlCommand();
                        cmdBulk.CommandType = CommandType.StoredProcedure;
                        cmdBulk.CommandText = "DELETE_FAILED_SMS";
                        cmdBulk.Parameters.Add(new System.Data.SqlClient.SqlParameter("@SMSPrimaryKey", PendingListSMS));
                        cmdBulk.Connection = trn.Connection;
                        cmdBulk.Transaction = trn;
                        cmdBulk.ExecuteNonQuery();
                        cmdBulk.Dispose();
                        trn.Commit();
                        trn.Dispose();
                    }
                    catch
                    {
                        trn.Rollback();
                        throw;
                    }
                    finally
                    {
                        trn.Dispose();
                    }
                }
            }
            catch
            {
                throw;
            }
        }

    }
}
