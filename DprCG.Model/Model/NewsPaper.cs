using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace DprCG.Model.Model
{
    public class NewsPaper
    {
    }
    public class NewsModel
    {
        public int? id { get; set; }
        public string? title_hindi { get; set; }
        public string? content_hindi { get; set; }
        public string? news_date { get; set; }
        public DateTime? publish_date { get; set; }
        public string? img_link { get; set; }
        public string? tag { get; set; }
    }
    public class GetNewsRequest
    {
        public DateTime? news_date { get; set; }
        public int? news_id { get; set; }
        public int? category_id { get; set; }
        public int? tag_id { get; set; }
        public int? district_id { get; set; }
        public string? dept_id { get; set; }
        public string? is_cabinet_news { get; set; }
        public string? is_header_news { get; set; }
        public string? is_cm_news { get; set; }

        public int? PageNo { get; set; } = 1;
        public int? PageSize { get; set; } = 20;
    }
    public class DistrictModel
    {
        public string district_id { get; set; }
        public string district { get; set; }
    }
    public class CategoryModel
    {
        public int id { get; set; }
        public string category { get; set; }
    }
    public class ProModel
    {
        public string name_H { get; set; }
        public string employee_cd { get; set; }
    }

    public class MediaModel
    {
        public int? id { get; set; }
        public string? filename { get; set; }
        public string? file_path { get; set; }
        public string? alt { get; set; }
        public string? title { get; set; }
    }

    public class PostEntryModel
    {
        public string? post_id { get; set; }
        public string? year { get; set; }
        public string? post_no { get; set; }
        public DateTime? post_date { get; set; }
        public DateTime? publish_date { get; set; }
        public int? district_id { get; set; }
        public string? pro_id { get; set; }
        public string? pro_name { get; set; }
        public string? param_link_hindi { get; set; }
        public string? param_link_english { get; set; }

        public string? title_english { get; set; }
        public string? expert_english { get; set; }
        public string? content_english { get; set; }

        public string? title_hindi { get; set; }
        public string? expert_hindi { get; set; }
        public string? content_hindi { get; set; }

        public string? featured_photo_hindi { get; set; }
        public string? alt_hindi { get; set; }
        public string? featured_title_hindi { get; set; }

        public string? featured_photo_english { get; set; }
        public string? alt_english { get; set; }
        public string? featured_title_english { get; set; }

        public string? category_hindi { get; set; }
        public string? category_english { get; set; }

        public string? tags_hindi { get; set; }
        public string? tags_english { get; set; }
                     
        public string? priority_hindi { get; set; }
        public string? priority_english { get; set; }

        public string? entry_by_user_id { get; set; }
        public string? entry_by_user_name { get; set; }
        public string? entry_by_type_cd { get; set; }
        public string? entry_by_type_name { get; set; }
                     
        public DateTime? entry_date { get; set; }
        public string? entry_time { get; set; }
        public string? entry_by_ip_address { get; set; }

        public string? parameter_name { get; set; }
        public string? meta_title_hindi { get; set; }
        public string? meta_title_english { get; set; }
        public string? meta_desc_hindi { get; set; }
        public string? meta_desc_english { get; set; }

        public string? is_hidden { get; set; }
        public string? is_publish { get; set; }
        public string? is_approved { get; set; }

        public string? is_header_news_eng { get; set; }
        public string? is_header_news_hindi { get; set; }

        public string? remark { get; set; }
        public int? Status_Hindi { get; set; }
        public int? Status_English { get; set; }
    }

    public class PostEntryRequest : PostEntryModel
    {
        public IFormFile? featured_photo_hindi_file { get; set; }
        public IFormFile? featured_photo_english_file { get; set; }
    }

    public class StatusModel
    {
        public string status { get; set; }
        public int flag { get; set; }
    }
    public class UsersActionMenuRequest
    {
        public string user_id { get; set; }
        public string user_type_cd { get; set; }
        public string Menu_Type { get; set; }   // Inbox / Created / Sent / Draft
        public string action_type { get; set; } = "";   // Inbox / Created / Sent / Draft
        public string district_id { get; set; } = ""; // Inbox / Created / Sent / Draft
       
    }
   
    public class DPRCG_ActionForward_Request
    {
        public string? forward_by_user_id { get; set; }
        public string? forward_by { get; set; }
        public string? forward_by_user_type_cd { get; set; }
        public string? status_cd { get; set; }
        public string data_type { get; set; }
    }
    public class GetUserActionRequest
    {
        public string user_id { get; set; }
        public string user_type_cd { get; set; }
        public string last_action_cd { get; set; }
    }

    public class ForwardPostRequest
    {
        public string? post_id_year_list { get; set; }
        public string? forward_to { get; set; }
        public string? forward_to_user_name { get; set; }
        public string? forward_to_type_cd { get; set; }
        public string? forward_to_type_name { get; set; }
        public DateTime? forward_date { get; set; }
        public string? forward_time { get; set; }
        public string? action_cd { get; set; }
        public string? action_name { get; set; }
        public string? status_reason_cd { get; set; }
        public string? user_id { get; set; }
        public string? user_name { get; set; }
        public string? type_cd { get; set; }
        public string? type_name { get; set; }
        public DateTime? date { get; set; }
        public string? time { get; set; }
        public string? ip_address { get; set; }
        public string? remark { get; set; }
    }
    public class ApprovePostRequest
    {
        public string? post_id_year_list { get; set; }   // e.g. "2026030001-2026,2026030002-2026"
        public string? action_cd { get; set; }
        public string? status_reason_cd { get; set; }
        public string? action_name { get; set; }

        public string? user_id { get; set; }
        public string? user_name { get; set; }

        public string? type_cd { get; set; }
        public string? type_name { get; set; }

        public DateTime? date { get; set; }
        public string? time { get; set; }

        public string? ip_address { get; set; }
        public string? remark { get; set; }
    }
    public class PublishPostRequest
    {
        public string? post_id_year_list { get; set; }   // "2026030001-2026,2026030002-2026"

        public string? action_cd { get; set; }
        public string? action_name { get; set; }
        public string? status_reason_cd { get; set; }

        public string? user_id { get; set; }
        public string? user_name { get; set; }

        public string? type_cd { get; set; }
        public string? type_name { get; set; }

        public DateTime? date { get; set; }
        public string? time { get; set; }

        public string? ip_address { get; set; }
        public string? remark { get; set; }
    }
    public class GetUserTypeRequest
    {
        public int status { get; set; } = 1;
    }
    public class LoginRequest
    {
        public string? user_id { get; set; }
        public string? login_user_type_cd { get; set; }
        public string? password_hash { get; set; }
        public string? seed { get; set; }
    }

    public class LoginResponse
    {
        public int success { get; set; }
        public string message { get; set; }
        public string user_id { get; set; }
        public string user_name { get; set; }
        public string employee_cd { get; set; }
        public string district_code { get; set; }
        public string first_login { get; set; }
       // public string login_user_type_name { get; set; }
    }
}
