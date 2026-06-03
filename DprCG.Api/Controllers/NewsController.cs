using DprCG.Model.Model;
using DprCG.Repository.Repositories.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;
using iText.Kernel.Pdf.Canvas.Parser.Listener;
namespace DprCG.Api.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class NewsController : ControllerBase
    {
        public IConfiguration _configuration;
        private readonly INewsRepository _newsRepository;
        private IWebHostEnvironment _hostingEnvironment;
        private static Dictionary<string, int> loginAttempts = new();
        private readonly ILogger<NewsController> _logger;
        // private readonly ErrorLog _errorLog;
        public NewsController(IConfiguration configuration, INewsRepository INewsRepository, IWebHostEnvironment hostingEnvironment, ILogger<NewsController> logger)
        {
            _configuration = configuration;
            _newsRepository = INewsRepository;

            _hostingEnvironment = hostingEnvironment;
            _logger = logger;
            //_errorLog = errorLog;
        }

        // 1️⃣ मुख्यमंत्री समाचार
        [HttpGet("cm-news")]
        public async Task<IActionResult> GetCMNews()
        {
            var result = await _newsRepository.GetCMNews();
            return Ok(result);
        }

        // 2️⃣ आज के समाचार
        [HttpGet("today-news")]
        public async Task<IActionResult> GetTodayNews()
        {
            var result = await _newsRepository.GetTodayNews(DateTime.Now.ToString("MM/dd/yyyy"));
            return Ok(result);
        }

        // 3️⃣ मंत्री मंडल समाचार
        [HttpGet("cabinet-news")]
        public async Task<IActionResult> GetCabinetNews()
        {
            var result = await _newsRepository.GetCabinetNews();
            return Ok(result);
        }

        [HttpGet("get-news")]
        public async Task<IActionResult> GetNews([FromQuery] GetNewsRequest request)
        {
            try
            {
                var result = await _newsRepository.GetNewsAsync(request);

                return Ok(new
                {
                    success = true,
                    message = "News fetched successfully",
                    data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error fetching news",
                    error = ex.Message
                });
            }
        }

        [HttpGet("get-category")]
        public async Task<IActionResult> GetCategory()
        {
            var data = await _newsRepository.GetCategory();
            return Ok(new { success = true, data });
        }
        [HttpGet("get-district")]
        public async Task<IActionResult> GetDistrict(string employeeCd)
        {
            var data = await _newsRepository.GetDistrict(employeeCd);
            return Ok(data);
        }

        [HttpGet("get-media")]
        public async Task<IActionResult> GetMedia(string type)
        {
            var data = await _newsRepository.GetMedia(type);
            return Ok(data);
        }
        [HttpGet("get-pro")]
        public async Task<IActionResult> GetPro()
        {
            var data = await _newsRepository.GetPro();
            return Ok(data);
        }
        [HttpPost("upload-image")]
        public async Task<IActionResult> UploadImage(IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                    return BadRequest("No file uploaded");

                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
                var ext = Path.GetExtension(file.FileName).ToLower();

                if (!allowedExtensions.Contains(ext))
                    return BadRequest("Invalid file type");

                //var folderPath = Path.Combine(_hostingEnvironment.WebRootPath, "public/uploads/ckeditor/images");

                var rootPath = _configuration["UploadImagePathUrl"];

                var folderPath = Path.Combine(rootPath, "public", "uploads", "ckeditor", "images");

                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

              

                var fileName = $"{DateTime.Now:yyyyMMddHHmmss}_{Guid.NewGuid()}{ext}";
                var filePath = Path.Combine(folderPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                var url = $"/public/uploads/ckeditor/images/{fileName}";

                await _newsRepository.UploadFile("image", file.FileName, url);

                return Ok(new
                {
                    uploaded = 1,
                    fileName = file.FileName,
                    url = url,
                    success =true
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost("upload-pdf")]
        public async Task<IActionResult> UploadPdf(IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                    return BadRequest("No file uploaded");

                var allowedExtensions = new[] { ".pdf" };
                var ext = Path.GetExtension(file.FileName).ToLower();

                if (!allowedExtensions.Contains(ext))
                    return BadRequest("Only PDF allowed");

                #region PDF Malware Scan

                using var ms = new MemoryStream();
                await file.CopyToAsync(ms);
                ms.Position = 0;

                using var pdfReader = new iText.Kernel.Pdf.PdfReader(ms);
                using var pdfDoc = new iText.Kernel.Pdf.PdfDocument(pdfReader);

                var sb = new StringBuilder();

                for (int i = 1; i <= pdfDoc.GetNumberOfPages(); i++)
                {
                    var strategy = new iText.Kernel.Pdf.Canvas.Parser.Listener.SimpleTextExtractionStrategy();
                    sb.Append(iText.Kernel.Pdf.Canvas.Parser.PdfTextExtractor.GetTextFromPage(pdfDoc.GetPage(i), strategy));
                }

                string lowerText = sb.ToString().ToLower();

                string[] dangerousKeywords =
                {
            "script",
            "javascript",
            "eval(",
            "onerror",
            "onload"
        };

                if (dangerousKeywords.Any(k => lowerText.Contains(k)))
                    return BadRequest("PDF contains malicious content");

                #endregion

                // var folderPath = Path.Combine(_hostingEnvironment.WebRootPath, "public/uploads/ckeditor/pdf");
                //var rootPath = _hostingEnvironment.WebRootPath ?? _hostingEnvironment.ContentRootPath;

                //var folderPath = Path.Combine(rootPath, "wwwroot/public/uploads/ckeditor/pdf");


                //if (!Directory.Exists(folderPath))
                //    Directory.CreateDirectory(folderPath);


                //var rootPath = _hostingEnvironment.WebRootPath ?? _hostingEnvironment.ContentRootPath;

               
                var rootPath = _configuration["UploadImagePathUrl"];

                var folderPath = Path.Combine(rootPath, "public", "uploads", "ckeditor", "pdf");

                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }


                

                var fileName = $"{DateTime.Now:yyyyMMddHHmmss}_{Guid.NewGuid()}{ext}";
                var filePath = Path.Combine(folderPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    ms.Position = 0;
                    await ms.CopyToAsync(stream);
                }

                var url = $"/public/uploads/ckeditor/pdf/{fileName}";

                await _newsRepository.UploadFile("pdf", file.FileName, url);

                return Ok(new
                {
                    uploaded = 1,
                    fileName = file.FileName,
                    url = url,
                    success = true
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        //[HttpPost("create-post")]
        //public async Task<IActionResult> CreatePost(PostEntryModel model)
        //{
        //    model.parameter_name = "Submit";

        //    var result = await _newsRepository.PostEntry(model);

        //    return Ok(new
        //    {
        //        success = result == 1
        //    });
        //}

        //[HttpPost("create-post")]
        //[Consumes("multipart/form-data")]
        //public async Task<IActionResult> CreatePost([FromForm] PostEntryRequest model)
        //{
        //    try
        //    {
        //        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };

        //        var rootPath = _hostingEnvironment.WebRootPath
        //                       ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");

        //        var baseFolder = Path.Combine(rootPath, "public", "uploads", "posts", "featured_photo");
        //        var hindiFolder = Path.Combine(baseFolder, "hindi");
        //        var englishFolder = Path.Combine(baseFolder, "english");

        //        Directory.CreateDirectory(hindiFolder);
        //        Directory.CreateDirectory(englishFolder);

        //        // 🔹 COMMON FILE SAVE FUNCTION
        //        async Task<string?> SaveFile(IFormFile file, string folder)
        //        {
        //            var ext = Path.GetExtension(file.FileName).ToLower();

        //            if (!allowedExtensions.Contains(ext))
        //                throw new Exception("Invalid file type");

        //            var fileName = $"{DateTimeOffset.Now.ToUnixTimeSeconds()}_{Guid.NewGuid().ToString("N").Substring(0, 12)}{ext}";
        //            var filePath = Path.Combine(folder, fileName);

        //            using var stream = new FileStream(filePath, FileMode.Create);
        //            await file.CopyToAsync(stream);

        //            return fileName;
        //        }

        //        // 🔹 Hindi Image
        //        if (model.featured_photo_hindi_file != null)
        //        {
        //            var fileName = await SaveFile(model.featured_photo_hindi_file, hindiFolder);
        //            model.featured_photo_hindi = $"/public/uploads/posts/featured_photo/hindi/{fileName}";
        //        }

        //        // 🔹 English Image
        //        if (model.featured_photo_english_file != null)
        //        {
        //            var fileName = await SaveFile(model.featured_photo_english_file, englishFolder);
        //            model.featured_photo_english = $"/public/uploads/posts/featured_photo/english/{fileName}";
        //        }

        //        model.parameter_name = "Submit";

        //        var result = await _newsRepository.PostEntry(model);

        //        return Ok(new
        //        {
        //            success = result == 1,
        //            post_id = model.post_id
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new
        //        {
        //            success = false,
        //            message = ex.Message
        //        });
        //    }
        //}


        [HttpPost("create-post")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CreatePost([FromForm] PostEntryRequest model)
        {
            try
            {
                _logger.LogInformation("CreatePost API called");

                _logger.LogInformation("Request Data: {@Model}", model);
                // ✅ STEP 1: Generate Post ID from Stored Procedure
                model.post_id = await _newsRepository.GetNextPostId();
                _logger.LogInformation("Generated Post ID: {PostId}", model.post_id);

                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };

                var rootPath = _configuration["UploadImagePathUrl"];

                var baseFolder = Path.Combine(rootPath, "public", "uploads", "posts", "featured_photo");
                var hindiFolder = Path.Combine(baseFolder, "hindi");
                var englishFolder = Path.Combine(baseFolder, "english");

                // ✅ Ensure folders exist (creates full path automatically)
                if (!Directory.Exists(hindiFolder))
                    Directory.CreateDirectory(hindiFolder);

                if (!Directory.Exists(englishFolder))
                    Directory.CreateDirectory(englishFolder);

                // 🔹 COMMON FILE SAVE FUNCTION
                async Task<string?> SaveFile(IFormFile file, string folder)
                {
                    var ext = Path.GetExtension(file.FileName).ToLower();

                    if (!allowedExtensions.Contains(ext))
                        throw new Exception("Only .jpg, .jpeg, .png allowed");

                    // ✅ Optional: File size check (200KB like old system)
                    if (file.Length > 204800)
                        throw new Exception("File size should be less than 200KB");

                    // ✅ Use POST ID (IMPORTANT CHANGE)
                    var fileName = $"PostFec_{model.post_id}_{DateTime.Now.Ticks}{ext}";
                    var filePath = Path.Combine(folder, fileName);

                    using var stream = new FileStream(filePath, FileMode.Create);
                    await file.CopyToAsync(stream);

                    return fileName;
                }

                // 🔹 Hindi Image
                if (model.featured_photo_hindi_file != null)
                {
                    var fileName = await SaveFile(model.featured_photo_hindi_file, hindiFolder);
                    model.featured_photo_hindi = $"/public/uploads/posts/featured_photo/hindi/{fileName}";
                    _logger.LogInformation("Hindi Image Received: {FileName}, Size: {Size}",
       model.featured_photo_hindi_file.FileName,
       model.featured_photo_hindi_file.Length);
                }

                // 🔹 English Image
                if (model.featured_photo_english_file != null)
                {
                    var fileName = await SaveFile(model.featured_photo_english_file, englishFolder);
                    model.featured_photo_english = $"/public/uploads/posts/featured_photo/english/{fileName}";
                }

                // ✅ STEP 2: Call SP
                model.parameter_name = "Submit";

                var result = await _newsRepository.PostEntry(model);

                return Ok(new
                {
                    success = result == 1,
                    post_id = model.post_id
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        //[HttpPost("update-post")]
        //public async Task<IActionResult> UpdatePost(PostEntryModel model)
        //{
        //    model.parameter_name = "Update";

        //    var result = await _newsRepository.PostEntry(model);

        //    return Ok(new
        //    {
        //        success = result == 1
        //    });
        //}

        //[HttpPost("update-post")]
        //[Consumes("multipart/form-data")]
        //public async Task<IActionResult> UpdatePost([FromForm] PostEntryRequest model)
        //{
        //    try
        //    {
        //        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };

        //        var rootPath = _hostingEnvironment.WebRootPath
        //                       ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");

        //        var baseFolder = Path.Combine(rootPath, "public", "uploads", "posts", "featured_photo");
        //        var hindiFolder = Path.Combine(baseFolder, "hindi");
        //        var englishFolder = Path.Combine(baseFolder, "english");

        //        Directory.CreateDirectory(hindiFolder);
        //        Directory.CreateDirectory(englishFolder);

        //        async Task<string?> SaveFile(IFormFile file, string folder)
        //        {
        //            var ext = Path.GetExtension(file.FileName).ToLower();

        //            if (!allowedExtensions.Contains(ext))
        //                throw new Exception("Invalid file type");

        //            var fileName = $"{DateTimeOffset.Now.ToUnixTimeSeconds()}_{Guid.NewGuid().ToString("N").Substring(0, 12)}{ext}";
        //            var filePath = Path.Combine(folder, fileName);

        //            using var stream = new FileStream(filePath, FileMode.Create);
        //            await file.CopyToAsync(stream);

        //            return fileName;
        //        }

        //        // 🔹 Replace Hindi Image if new uploaded
        //        if (model.featured_photo_hindi_file != null)
        //        {
        //            var fileName = await SaveFile(model.featured_photo_hindi_file, hindiFolder);
        //            model.featured_photo_hindi = $"/public/uploads/posts/featured_photo/hindi/{fileName}";
        //        }

        //        // 🔹 Replace English Image if new uploaded
        //        if (model.featured_photo_english_file != null)
        //        {
        //            var fileName = await SaveFile(model.featured_photo_english_file, englishFolder);
        //            model.featured_photo_english = $"/public/uploads/posts/featured_photo/english/{fileName}";
        //        }

        //        model.parameter_name = "Update";

        //        var result = await _newsRepository.PostEntry(model);

        //        return Ok(new
        //        {
        //            success = result == 1
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new
        //        {
        //            success = false,
        //            message = ex.Message
        //        });
        //    }
        //}


        [HttpPost("update-post")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdatePost([FromForm] PostEntryRequest model)
        {
            try
            {
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };

                var rootPath = _configuration["UploadImagePathUrl"];

                var baseFolder = Path.Combine(rootPath, "public", "uploads", "posts", "featured_photo");
                var hindiFolder = Path.Combine(baseFolder, "hindi");
                var englishFolder = Path.Combine(baseFolder, "english");

                Directory.CreateDirectory(hindiFolder);
                Directory.CreateDirectory(englishFolder);

                // 🔹 COMMON SAVE METHOD (SAME AS CREATE)
                async Task<string> SaveFile(IFormFile file, string folder)
                {
                    var ext = Path.GetExtension(file.FileName).ToLower();

                    if (!allowedExtensions.Contains(ext))
                        throw new Exception("Only .jpg, .jpeg, .png allowed");

                    if (file.Length > 204800)
                        throw new Exception("File size should be less than 200KB");

                    // ✅ SAME FORMAT AS CREATE
                    var fileName = $"PostFec_{model.post_id}_{DateTime.Now.Ticks}{ext}";
                    var filePath = Path.Combine(folder, fileName);

                    using var stream = new FileStream(filePath, FileMode.Create);
                    await file.CopyToAsync(stream);

                    return fileName;
                }

                // 🔹 DELETE OLD FILE FUNCTION
                void DeleteOldFile(string? filePath)
                {
                    if (string.IsNullOrEmpty(filePath)) return;

                    var fullPath = Path.Combine(rootPath, filePath.TrimStart('/'));

                    if (System.IO.File.Exists(fullPath))
                    {
                        System.IO.File.Delete(fullPath);
                    }
                }

                // 🔹 HINDI IMAGE UPDATE
                if (model.featured_photo_hindi_file != null)
                {
                    // delete old
                    DeleteOldFile(model.featured_photo_hindi);

                    var fileName = await SaveFile(model.featured_photo_hindi_file, hindiFolder);
                    model.featured_photo_hindi = $"/public/uploads/posts/featured_photo/hindi/{fileName}";
                }
                // else keep old value (important)

                // 🔹 ENGLISH IMAGE UPDATE
                if (model.featured_photo_english_file != null)
                {
                    // delete old
                    DeleteOldFile(model.featured_photo_english);

                    var fileName = await SaveFile(model.featured_photo_english_file, englishFolder);
                    model.featured_photo_english = $"/public/uploads/posts/featured_photo/english/{fileName}";
                }
                // else keep old value

                // ✅ CALL STORED PROCEDURE
                model.parameter_name = "Update";

                var result = await _newsRepository.PostEntry(model);

                return Ok(new
                {
                    success = result == 1,
                    post_id = model.post_id
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }
        [HttpGet("user-action-menu")]
        public async Task<IActionResult> GetUsersActionMenu([FromQuery] UsersActionMenuRequest request)
        {
            try
            {
                var result = await _newsRepository.GetUsersActionMenu(request);

                return Ok(new
                {
                    success = true,
                    message = "Data fetched successfully",
                    data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error fetching data",
                    error = ex.Message
                });
            }
        }

        [HttpGet("dprcg-action-forward")]
        public async Task<IActionResult> DPRCG_ActionForward([FromQuery] DPRCG_ActionForward_Request request)
        {
            try
            {
                var result = await _newsRepository.DPRCG_ActionForward(request);

                return Ok(new
                {
                    success = true,
                    message = "Data fetched successfully",
                    data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error fetching data",
                    error = ex.Message
                });
            }
        }
        [HttpGet("get-user-action")]
        public async Task<IActionResult> GetUserAction([FromQuery] GetUserActionRequest request)
        {
            try
            {
                var result = await _newsRepository.GetUserAction(request);

                return Ok(new
                {
                    success = true,
                    message = "Data fetched successfully",
                    data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error fetching data",
                    error = ex.Message
                });
            }
        }
        [HttpPost("forward-post")]
        public async Task<IActionResult> ForwardPost([FromBody] ForwardPostRequest request)
        {
            try
            {
                var result = await _newsRepository.ForwardPost(request);

                return Ok(new
                {
                    success = true,
                    message = "Post forwarded successfully",
                    data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error forwarding post",
                    error = ex.Message
                });
            }
        }
        [HttpPost("approve-post")]
        public async Task<IActionResult> ApprovePost([FromBody] ApprovePostRequest request)
        {
            try
            {
                // Auto set date & time if needed
                request.date = request.date == default ? DateTime.Now : request.date;
                request.time = string.IsNullOrEmpty(request.time)
                                ? DateTime.Now.ToString("HH:mm:ss")
                                : request.time;

                var result = await _newsRepository.ApprovePostAsync(request);

                return Ok(new
                {
                    success = result == 1,
                    message = result == 1 ? "Post approved successfully" : "Approval failed"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error while approving post",
                    error = ex.Message
                });
            }
        }
        [HttpPost("publish-post")]
        public async Task<IActionResult> PublishPost([FromBody] PublishPostRequest request)
        {
            try
            {
                // Auto set date/time if not passed
                request.date = request.date == default ? DateTime.Now : request.date;
                request.time = string.IsNullOrEmpty(request.time)
                                ? DateTime.Now.ToString("HH:mm:ss")
                                : request.time;

                var result = await _newsRepository.PublishPostAsync(request);

                return Ok(new
                {
                    success = result == 1,
                    message = result == 1 ? "Post published successfully" : "Publish failed"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error while publishing post",
                    error = ex.Message
                });
            }
        }

        [HttpPost("get-user-type")]
        public async Task<IActionResult> GetUserType([FromBody] GetUserTypeRequest request)
        {
            try
            {
                var (data, returnVal) = await _newsRepository.GetUserTypeAsync(request);

                return Ok(new
                {
                    success = returnVal == 1,
                    returnVal = returnVal,
                    data = data
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        [HttpGet("seed")]
        public IActionResult GetSeed()
        {
            var seed = new Random().Next(10000000, 99999999).ToString();
            return Ok(new { seed });
        }

        //[HttpPost("login")]
        //public async Task<IActionResult> Login([FromBody] LoginRequest req)
        //{
        //    string key = req.user_id + "_" + req.login_user_type_cd;

        //    // Step 1: Check attempts
        //    if (loginAttempts.ContainsKey(key) && loginAttempts[key] >= 3)
        //    {
        //        await _newsRepository.LockUser(req.user_id, req.login_user_type_cd);

        //        return Ok(new
        //        {
        //            success = false,
        //            message = "Account locked due to 3 failed attempts"
        //        });
        //    }

        //    // Step 2: Call SP
        //    var result = await _newsRepository.Login(
        //        req.user_id,
        //        req.login_user_type_cd,
        //        req.password_hash,
        //        req.seed
        //    );

        //    // Step 3: Handle result
        //    if (result.success == 1)
        //    {
        //        // Reset attempts
        //        if (loginAttempts.ContainsKey(key))
        //            loginAttempts.Remove(key);

        //        return Ok(result);
        //    }
        //    else
        //    {
        //        // Increase attempt
        //        if (!loginAttempts.ContainsKey(key))
        //            loginAttempts[key] = 0;

        //        loginAttempts[key]++;

        //        return Ok(new
        //        {
        //            success = false,
        //            message = result.message,
        //            attempt = loginAttempts[key]
        //        });
        //    }
        //}


        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest req)
        {
            string key = req.user_id + "_" + req.login_user_type_cd;

            // Step 1: Check attempts
            //if (loginAttempts.ContainsKey(key) && loginAttempts[key] >= 3)
            //{
            //    await _newsRepository.LockUser(req.user_id, req.login_user_type_cd);

            //    return Ok(new
            //    {
            //        success = false,
            //        message = "Account locked due to 3 failed attempts"
            //    });
            //}

            // Step 2: Call SP
            var result = await _newsRepository.Login(
                req.user_id,
                req.login_user_type_cd,
                req.password_hash,
                req.seed
            );

            // 🔴 FIX 1: Null check (important)
            if (result == null)
            {
                return Ok(new
                {
                    success = false,
                    message = "No response from server"
                });
            }

            // Step 3: Handle result
            if (result.success == 1)
            {
                // Reset attempts
                if (loginAttempts.ContainsKey(key))
                    loginAttempts.Remove(key);

                return Ok(new
                {
                    success = true,
                    message = result.message,
                    user_id = result.user_id,
                    user_name = result.user_name,
                    employee_cd = result.employee_cd,
                    district_code = result.district_code,
                    first_login = result.first_login
                });
            }
            else
            {
                // Increase attempt
                if (!loginAttempts.ContainsKey(key))
                    loginAttempts[key] = 0;

                loginAttempts[key]++;

                return Ok(new
                {
                    success = false,
                    message = result.message ?? "Invalid User ID or Password", // 🔴 FIX 2
                    attempt = loginAttempts[key]
                });
            }
        }

        [HttpGet("user-action-status")]
        public async Task<IActionResult> GetActionStatus(string roleType, int status)
        {
            var result = await _newsRepository.GetActionStatus(roleType, status);

            if (result == null || !result.Any())
                return NotFound("No data found");

            return Ok(result);
        }
        [HttpGet("get-post")]
        public async Task<IActionResult> GetPost(int id, int year)
        {
            try
            {
                var result = await _newsRepository.GetPostByIdAndYear(id, year);

                if (result == null)
                    return NotFound(new
                    {
                        success = false,
                        message = "Post not found"
                    });

                return Ok(new
                {
                    success = true,
                    data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        [HttpGet("get-status")]
        public async Task<IActionResult> GetStatus()
        {
            try
            {
                var data = await _newsRepository.GetStatus();

                return Ok(new
                {
                    success = true,
                    result = data
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }
    }
}
