using DprCG.Model.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DprCG.Repository.Repositories.Interfaces
{
    public interface INewsRepository
    {
        Task<IEnumerable<NewsModel>> GetCMNews();

        Task<IEnumerable<NewsModel>> GetTodayNews(string news_date);

        Task<IEnumerable<NewsModel>> GetCabinetNews();
        Task<IEnumerable<dynamic>> GetNewsAsync(GetNewsRequest request);
        Task<IEnumerable<CategoryModel>> GetCategory();
        Task<IEnumerable<DistrictModel>> GetDistrict( string employeeCd);
        Task<IEnumerable<MediaModel>> GetMedia(string type);

        Task<int> UploadFile(string type, string name, string path);

        Task<int> PostEntry(PostEntryModel model);
        Task<string> GetNextPostId();
        Task<IEnumerable<StatusModel>> GetStatus();
        Task<IEnumerable<dynamic>> GetUsersActionMenu(UsersActionMenuRequest request);
        Task<dynamic> DPRCG_ActionForward(DPRCG_ActionForward_Request request);
        Task<dynamic> GetUserAction(GetUserActionRequest request);
        Task<dynamic> ForwardPost(ForwardPostRequest request);
        Task<int> ApprovePostAsync(ApprovePostRequest model);
        Task<int> PublishPostAsync(PublishPostRequest model);
        Task<(IEnumerable<dynamic> data, int returnVal)> GetUserTypeAsync(GetUserTypeRequest request);
        Task<LoginResponse> Login(string userId, string type, string hash, string seed);
        Task LockUser(string userId, string type);
        Task<IEnumerable<dynamic>> GetActionStatus(string roleType, int status);
        Task<dynamic> GetPostByIdAndYear(int id, int year);
        Task<IEnumerable<ProModel>> GetPro();


    }

}
