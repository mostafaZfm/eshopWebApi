using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Principal;
using WebApplication1.Data;
using WebApplication1.Dtos;
using WebApplication1.Model;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HomeController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<AccountController> _logger;

        public HomeController(ApplicationDbContext context, ILogger<AccountController> logger)
        {
            _context = context;
            _logger = logger;
        }
        /// <summary>
        /// تماس با ما
        /// </summary>
        /// <param name="contactUs">تماس با ما</param>
        /// <returns>نتیجه ثبت پیام</returns>
        [HttpPost("ContactUs")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<AccountDto>>> RegisterContactUs(ContactUsDto contactUsDto)
        {
            try
            {
                // 1. اعتبارسنجی مدل
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();

                    return StatusCode(200, new ApiResponse<object>
                    {
                        Success = false,
                        Message = "اطلاعات ورودی نامعتبر است",
                        Errors = errors
                    });
                }


                // 6. ایجاد حساب کاربری جدید
                var message = new contactUs
                {
                    email = contactUsDto.Email.ToLower().Trim(),
                    nameFamily = contactUsDto.NameFamily?.ToLower().Trim(),
                    phone = contactUsDto.PhoneNumber?.Trim(),
                    subject = contactUsDto.Subject.Trim(),
                    message = contactUsDto.Message?.Trim(),
                };

                // 7. ذخیره در دیتابیس
                _context.ContactUs.Add(message);
                if (await _context.SaveChangesAsync() != -1)
                    return StatusCode(200, new ApiResponse<object>
                    {
                        Success = true,
                        Message = "پیام شما با موفقیت ارسال شد",
                    });
                else return StatusCode(200, new ApiResponse<object>
                {
                    Success = false,
                    Message = "خطایی در ارسال پیام بوجود آمده است",
                });
            }
            catch (DbUpdateException ex)
            {
                // مدیریت خطاهای دیتابیس
                _logger.LogError(ex, "خطا در ثبت اطلاعات در دیتابیس");

                return StatusCode(500, new ApiResponse<object>
                {
                    Success = false,
                    Message = "خطایی در ثبت اطلاعات رخ داده است",
                    Errors = new List<string> { "Database error occurred" }
                });
            }
            catch (Exception ex)
            {
                // مدیریت سایر خطاها
                _logger.LogError(ex, "خطای ناشناخته در ثبت نام");

                return StatusCode(500, new ApiResponse<object>
                {
                    Success = false,
                    Message = "خطای داخلی سرور",
                    Errors = new List<string> { "Internal server error" }
                });
            }
        }

    }
}
