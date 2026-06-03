using Dapper;
using DprCG.Model.Model;
using DprCG.Repository.BaseRepository;
using DprCG.Repository.Repositories.Interfaces;
using System.Data.SqlClient;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DprCG.Repository.Repositories.Repository.NewsRepository;

namespace DprCG.Repository.Repositories.Repository
{

    public class NewsRepository : DprCGRepositoryBase, INewsRepository
    {
        private readonly ILogger<NewsRepository> _logger;
        public NewsRepository(IDprCGDBConnectionFactory DprCGDBConnectionFactory, ILogger<NewsRepository> logger) : base(DprCGDBConnectionFactory)
            {
            _logger = logger;
        }


            public async Task<IEnumerable<NewsModel>> GetCMNews()
        {
            var param = new DynamicParameters();
            param.Add("@is_cm_news", "Y");

            return await Connection.QueryAsync<NewsModel>(
                "Hi_GetNews_List",
                param,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<IEnumerable<NewsModel>> GetTodayNews(string news_date)
        {
            var param = new DynamicParameters();
            param.Add("@news_date", news_date);

            return await Connection.QueryAsync<NewsModel>(
                "Hi_GetNews_List",
                param,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<IEnumerable<NewsModel>> GetCabinetNews()
        {
            var param = new DynamicParameters();
            param.Add("@is_cabinet_news", "Y");

            return await Connection.QueryAsync<NewsModel>(
                "Hi_GetNews_List",
                param,
                commandType: CommandType.StoredProcedure);
        }
        public async Task<IEnumerable<dynamic>> GetNewsAsync(GetNewsRequest request)
        {
            

            var param = new DynamicParameters();

            param.Add("@news_date", request.news_date);
            param.Add("@news_id", request.news_id);
            param.Add("@category_id", request.category_id);
            param.Add("@tag_id", request.tag_id);
            param.Add("@district_id", request.district_id);
            param.Add("@dept_id", request.dept_id);
            param.Add("@is_cabinet_news", request.is_cabinet_news);
            param.Add("@is_header_news", request.is_header_news);
            param.Add("@is_cm_news", request.is_cm_news);
            param.Add("@PageNo", request.PageNo);
            param.Add("@PageSize", request.PageSize);

            var result = await Connection.QueryAsync<dynamic>(
                "Hi_GetNews_Final",
                param,
                commandType: CommandType.StoredProcedure
            );

            return result;
        }

        public async Task<IEnumerable<CategoryModel>> GetCategory()
        {
            // using var conn = _db.CreateConnection();

            var result = await Connection.QueryAsync<CategoryModel>(
                "Get_Category",
                commandType: CommandType.StoredProcedure);

            return result;
        }

        public async Task<IEnumerable<DistrictModel>> GetDistrict(string employeeCd)
        {
            //using var conn = _db.CreateConnection();

            var result = await Connection.QueryAsync<DistrictModel>(
                "Get_District",
                new { employee_cd = employeeCd },
                commandType: CommandType.StoredProcedure);

            return result;
        }

        public async Task<IEnumerable<MediaModel>> GetMedia(string type)
        {
            return await Connection.QueryAsync<MediaModel>(
                "Get_TodayImage_PDF",
                new { type = type },
                commandType: CommandType.StoredProcedure);
        }

        public async Task<int> UploadFile(string type, string name, string path)
        {
            var param = new DynamicParameters();
            param.Add("@file_type", type);
            param.Add("@file_name", name);
            param.Add("@file_path", path);

            param.Add("@returnval", dbType: DbType.Int32,
                direction: ParameterDirection.ReturnValue);

            await Connection.ExecuteAsync("Upload_PostFile",
                param,
                commandType: CommandType.StoredProcedure);

            return param.Get<int>("@returnval");
        }

        //public async Task<int> PostEntry(PostEntryModel model)
        //{
        //    var param = new DynamicParameters();

        //    param.Add("@post_id", model.post_id);
        //    param.Add("@year", model.year);
        //    param.Add("@post_no", model.post_no);
        //    param.Add("@post_date", model.post_date);
        //    param.Add("@publish_date", model.publish_date);
        //    param.Add("@district_id", model.district_id);

        //    param.Add("@param_link_hindi", model.param_link_hindi);
        //    param.Add("@param_link_english", model.param_link_english);

        //    param.Add("@title_english", model.title_english);
        //    param.Add("@expert_english", model.expert_english);
        //    param.Add("@content_english", model.content_english);

        //    param.Add("@title_hindi", model.title_hindi);
        //    param.Add("@expert_hindi", model.expert_hindi);
        //    param.Add("@content_hindi", model.content_hindi);

        //    param.Add("@featured_photo_hindi", model.featured_photo_hindi);
        //    param.Add("@alt_hindi", model.alt_hindi);
        //    param.Add("@featured_title_hindi", model.featured_title_hindi);

        //    param.Add("@featured_photo_english", model.featured_photo_english);
        //    param.Add("@alt_english", model.alt_english);
        //    param.Add("@featured_title_english", model.featured_title_english);

        //    param.Add("@category_hindi", model.category_hindi);
        //    param.Add("@category_english", model.category_english);

        //    param.Add("@tags_hindi", model.tags_hindi);
        //    param.Add("@tags_english", model.tags_english);

        //    param.Add("@base_dept_idHindi", "");
        //    param.Add("@base_dept_idEnglish", "");

        //    param.Add("@is_hidden", "N");
        //    param.Add("@is_publish", "N");
        //    param.Add("@is_approved", "N");

        //    param.Add("@priority_hindi", model.priority_hindi);
        //    param.Add("@priority_english", model.priority_english);

        //    param.Add("@is_header_news_eng", "Y");
        //    param.Add("@is_header_news_hindi", "Y");

        //    param.Add("@meta_title_hindi", model.meta_title_hindi);
        //    param.Add("@meta_title_english", model.meta_title_english);
        //    param.Add("@meta_desc_hindi", model.meta_desc_hindi);
        //    param.Add("@meta_desc_english", model.meta_desc_english);

        //    param.Add("@entry_by_user_id", model.entry_by_user_id);
        //    param.Add("@entry_by_user_name", model.entry_by_user_name);
        //    param.Add("@entry_by_type_cd", model.entry_by_type_cd);
        //    param.Add("@entry_by_type_name", model.entry_by_type_name);

        //    param.Add("@entry_date", model.entry_date);
        //    param.Add("@entry_time", model.entry_time);
        //    param.Add("@entry_by_ip_address", model.entry_by_ip_address);

        //    param.Add("@current_status_cd", "05");
        //    param.Add("@current_status_name", "Created");

        //    param.Add("@remark", model.remark);

        //    param.Add("@parameter_name", model.parameter_name);

        //    param.Add("@returnval", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

        //    await Connection.ExecuteAsync(
        //        "PostEntry",
        //        param,
        //        commandType: CommandType.StoredProcedure);

        //    return param.Get<int>("@returnval");
        //}



        public async Task<int> PostEntry(PostEntryModel model)
        {
            try
            {
            _logger.LogInformation("PostEntry START {@Model}", model);
            var param = new DynamicParameters();

            param.Add("@post_id", model.post_id);
            param.Add("@year", model.year);
            param.Add("@post_no", model.post_no);
            param.Add("@post_date", model.post_date);
            param.Add("@publish_date", model.publish_date);
            param.Add("@district_id", model.district_id);

            // ✅ NEW FIELDS
            param.Add("@pro_id", model.pro_id);
            param.Add("@pro_name", model.pro_name);

            param.Add("@param_link_hindi", model.param_link_hindi);
            param.Add("@param_link_english", model.param_link_english);

            param.Add("@title_english", model.title_english);
            param.Add("@expert_english", model.expert_english);
            param.Add("@content_english", model.content_english);

            param.Add("@title_hindi", model.title_hindi);
            param.Add("@expert_hindi", model.expert_hindi);
            param.Add("@content_hindi", model.content_hindi);

            param.Add("@featured_photo_hindi", model.featured_photo_hindi);
            param.Add("@alt_hindi", model.alt_hindi);
            param.Add("@featured_title_hindi", model.featured_title_hindi);

            param.Add("@featured_photo_english", model.featured_photo_english);
            param.Add("@alt_english", model.alt_english);
            param.Add("@featured_title_english", model.featured_title_english);

            param.Add("@category_hindi", model.category_hindi);
            param.Add("@category_english", model.category_english);

            param.Add("@tags_hindi", model.tags_hindi);
            param.Add("@tags_english", model.tags_english);

            param.Add("@base_dept_idHindi", "");
            param.Add("@base_dept_idEnglish", "");

            param.Add("@is_hidden", "N");

            // ⚠️ FIX: Your SP uses varchar '0'
            param.Add("@is_publish", "0");

            param.Add("@is_approved", "N");

            param.Add("@priority_hindi", model.priority_hindi);
            param.Add("@priority_english", model.priority_english);

            param.Add("@is_header_news_eng", "Y");
            param.Add("@is_header_news_hindi", "Y");

            param.Add("@meta_title_hindi", model.meta_title_hindi);
            param.Add("@meta_title_english", model.meta_title_english);
            param.Add("@meta_desc_hindi", model.meta_desc_hindi);
            param.Add("@meta_desc_english", model.meta_desc_english);

            param.Add("@entry_by_user_id", model.entry_by_user_id);
            param.Add("@entry_by_user_name", model.entry_by_user_name);
            param.Add("@entry_by_type_cd", model.entry_by_type_cd);
            param.Add("@entry_by_type_name", model.entry_by_type_name);

            param.Add("@entry_date", model.entry_date);
            param.Add("@entry_time", model.entry_time);
            param.Add("@entry_by_ip_address", model.entry_by_ip_address);

            param.Add("@current_status_cd", "05");
            param.Add("@current_status_name", "Created");

            param.Add("@remark", model.remark);

            param.Add("@parameter_name", model.parameter_name);

            // ✅ NEW STATUS FIELDS
            param.Add("@Status_Hindi", model.Status_Hindi);
            param.Add("@Status_English", model.Status_English);

            param.Add("@returnval", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

            // ✅ IMPORTANT: CALL NEW SP
            await Connection.ExecuteAsync(
                "PostEntry_local",
                param,
                commandType: CommandType.StoredProcedure);

            int returnVal =   param.Get<int>("@returnval");
            _logger.LogInformation("SP Completed. ReturnVal: {ReturnVal}", returnVal);
            return returnVal;
        }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error in PostEntry {@Model}", model);
        throw;
    }

}
        public async Task<string> GetNextPostId()
        {
            var result = await Connection.QueryFirstOrDefaultAsync<string>(
                "GetNextPostId",
                commandType: CommandType.StoredProcedure
            );

            return result;
        }

        public async Task<IEnumerable<StatusModel>> GetStatus()
        {
            var result = await Connection.QueryAsync<StatusModel>(
                "GetStatus",
                commandType: CommandType.StoredProcedure
            );

            return result;
        }
        public async Task<IEnumerable<dynamic>> GetUsersActionMenu(UsersActionMenuRequest request)
        {
           

            var parameters = new DynamicParameters();
            parameters.Add("@user_id", request.user_id);
            parameters.Add("@user_type_cd", request.user_type_cd);
            parameters.Add("@Menu_Type", request.Menu_Type);
            parameters.Add("@district_id", request.district_id);
            parameters.Add("@action_type", request.action_type);


            var result = await Connection.QueryAsync(
                "UsersActionMenu",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return result;
        }
        public async Task<dynamic> DPRCG_ActionForward(DPRCG_ActionForward_Request request)
        {
            var dp = new DynamicParameters();

            dp.Add("@forward_by_user_id", request.forward_by_user_id);
            dp.Add("@forward_by", request.forward_by);
            dp.Add("@forward_by_user_type_cd", request.forward_by_user_type_cd);
            dp.Add("@status_cd", request.status_cd);
            dp.Add("@data_type", request.data_type);

            var result = await Connection.QueryAsync<dynamic>(
                "DPRCG_ActionForward",
                dp,
                commandType: CommandType.StoredProcedure
            );

            return result;
        }

        public async Task<dynamic> GetUserAction(GetUserActionRequest request)
        {
            var dp = new DynamicParameters();

            dp.Add("@user_id", request.user_id);
            dp.Add("@user_type_cd", request.user_type_cd);
            dp.Add("@last_action_cd", request.last_action_cd ?? "");

            var result = await Connection.QueryAsync<dynamic>(
                "GET_UserAction",
                dp,
                commandType: CommandType.StoredProcedure
            );

            return result;
        }


        public async Task<dynamic> ForwardPost(ForwardPostRequest request)
        {
            var dp = new DynamicParameters();

            dp.Add("@post_id_year_list", request.post_id_year_list);
            dp.Add("@forward_to", request.forward_to);
            dp.Add("@forward_to_user_name", request.forward_to_user_name);
            dp.Add("@forward_to_type_cd", request.forward_to_type_cd);
            dp.Add("@forward_to_type_name", request.forward_to_type_name);
            dp.Add("@forward_date", request.forward_date);
            dp.Add("@forward_time", request.forward_time);
            dp.Add("@action_cd", request.action_cd);
            dp.Add("@action_name", request.action_name ?? "");
            dp.Add("@status_reason_cd", request.status_reason_cd);
            dp.Add("@user_id", request.user_id);
            dp.Add("@user_name", request.user_name);
            dp.Add("@type_cd", request.type_cd);
            dp.Add("@type_name", request.type_name);
            dp.Add("@date", request.date);
            dp.Add("@time", request.time);
            dp.Add("@ip_address", request.ip_address);
            dp.Add("@remark", request.remark);

            // 👇 capture RETURN value
            dp.Add("@returnval", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

            await Connection.ExecuteAsync(
                "P_ForwardPost",
                dp,
                commandType: CommandType.StoredProcedure
            );

            var result = dp.Get<int>("@returnval");

            return new
            {
                return_value = result
            };
        }

        public async Task<int> ApprovePostAsync(ApprovePostRequest model)
        {
           

            var parameters = new DynamicParameters();

            parameters.Add("@post_id_year_list", model.post_id_year_list);
            parameters.Add("@action_cd", model.action_cd);
            parameters.Add("@status_reason_cd", model.status_reason_cd);
            parameters.Add("@action_name", model.action_name);

            parameters.Add("@user_id", model.user_id);
            parameters.Add("@user_name", model.user_name);

            parameters.Add("@type_cd", model.type_cd);
            parameters.Add("@type_name", model.type_name);

            parameters.Add("@date", model.date);
            parameters.Add("@time", model.time);

            parameters.Add("@ip_address", model.ip_address);
            parameters.Add("@remark", model.remark);

            parameters.Add("@returnval", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

            await Connection.ExecuteAsync(
                "P_ApprovePost",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return parameters.Get<int>("@returnval");
        }

        public async Task<int> PublishPostAsync(PublishPostRequest model)
        {
            

            var parameters = new DynamicParameters();

            parameters.Add("@post_id_year_list", model.post_id_year_list);
            parameters.Add("@action_cd", model.action_cd);
            parameters.Add("@action_name", model.action_name);
            parameters.Add("@status_reason_cd", model.status_reason_cd);

            parameters.Add("@user_id", model.user_id);
            parameters.Add("@user_name", model.user_name);

            parameters.Add("@type_cd", model.type_cd);
            parameters.Add("@type_name", model.type_name);

            parameters.Add("@date", model.date);
            parameters.Add("@time", model.time);

            parameters.Add("@ip_address", model.ip_address);
            parameters.Add("@remark", model.remark);

            parameters.Add("@returnval", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

            await Connection.ExecuteAsync(
                "P_PublishPost",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return parameters.Get<int>("@returnval");
        }

        public async Task<(IEnumerable<dynamic> data, int returnVal)> GetUserTypeAsync(GetUserTypeRequest request)
        {
           
            var parameters = new DynamicParameters();

            // ✅ Direct mapping (NO foreach)
            parameters.Add("@status", request.status);

            // ✅ Capture RETURN value (important)
            parameters.Add("@returnval", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

            var data = await Connection.QueryAsync(
                "Get_User_Type",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            int returnVal = parameters.Get<int>("@returnval");

            return (data, returnVal);
        }

        //public async Task<dynamic> Login(string userId, string type, string hash, string seed)
        //{
        //    return await Connection.QueryFirstOrDefaultAsync(
        //        "P_LoginUser",
        //        new
        //        {
        //            user_id = userId,
        //            login_user_type_cd = type,
        //            password_hash = hash,
        //            seed = seed
        //        },
        //        commandType: CommandType.StoredProcedure
        //    );
        //}

        public async Task<LoginResponse> Login(string userId, string type, string hash, string seed)
        {
            return await Connection.QueryFirstOrDefaultAsync<LoginResponse>(
                "P_LoginUser",
                new
                {
                    user_id = userId,
                    login_user_type_cd = type,
                    password_hash = hash,
                    seed = seed
                },
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task LockUser(string userId, string type)
        {
            await Connection.ExecuteAsync(@"
            UPDATE DeptUser_Login 
            SET account_locked = 'Y',
                locked_at = GETDATE(),
                locked_ip = CONVERT(char(15), CONNECTIONPROPERTY('client_net_address'))
            WHERE user_id = @userId 
            AND login_user_type_cd = @type",
                new { userId, type });
        }

        public async Task<IEnumerable<dynamic>> GetActionStatus(string roleType, int status)
        {
            return await Connection.QueryAsync(
                "GetActionStatus",
                new { role_type = roleType, status = status },
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<dynamic> GetPostByIdAndYear(int id, int year)
        {
            
                var parameters = new DynamicParameters();
                parameters.Add("@id", id);
                parameters.Add("@Year", year);

                var result = await Connection.QueryFirstOrDefaultAsync(
                    "GetPostByIdAndYear",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return result;
            
        }
        public async Task<IEnumerable<ProModel>> GetPro()
        {
            var result = await Connection.QueryAsync<ProModel>(
                "Get_PRO",
                commandType: CommandType.StoredProcedure);

            return result;
        }
    }

  

    }
