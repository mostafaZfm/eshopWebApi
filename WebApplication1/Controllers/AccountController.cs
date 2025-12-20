using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Dtos;
using WebApplication1.Model;
using WebApplication1.Services.Login;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<AccountController> _logger;
        private readonly JwtService _jwtService;



        public AccountController(ApplicationDbContext context, ILogger<AccountController> logger,JwtService jwtService)
        {
            _context = context;
            _logger = logger;
            _jwtService = jwtService;
        }

        /// <summary>
        /// دریافت محصول بر اساس شناسه
        /// </summary>
        /// <param name="id">شناسه محصول</param>
        /// <returns>اطلاعات محصول</returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<account>> GetAccount(int id)
        {
            var account = await _context.Accounts.FindAsync(id);

            if (account == null)
            {
                return NotFound();
            }

            return account;
        }

        /// <summary>
        /// ایجاد محصول جدید
        /// </summary>
        /// <param name="account">اطلاعات محصول جدید</param>
        /// <returns>محصول ایجاد شده</returns>
        //[HttpPost]
        //public async Task<ActionResult<account>> PostProduct(account account)
        //{

        //    _context.Accounts.Add(account);
        //    await _context.SaveChangesAsync();

        //    return CreatedAtAction(nameof(GetAccount), new { id = account.id }, account);
        //}



        /// <summary>
        /// ایجاد حساب کاربری جدید
        /// </summary>
        /// <param name="account">اطلاعات حساب کاربری</param>
        /// <returns>نتیجه عملیات ثبت نام</returns>
        [HttpPost("register")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<AccountDto>>> Register(RegisterDto registerDto)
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

                    return BadRequest(new ApiResponse<object>
                    {
                        Success = false,
                        Message = "اطلاعات ورودی نامعتبر است",
                        Errors = errors
                    });
                }

                // 2. بررسی تکراری نبودن ایمیل
                var emailExists = await _context.Accounts
                    .AnyAsync(a => a.email.ToLower() == registerDto.Email.ToLower());

                if (emailExists)
                {
                    return StatusCode(200,new ApiResponse<object>
                    {
                        Success = false,
                        Message = "ایمیل وارد شده قبلاً ثبت شده است",
                        Errors = new List<string> { "Email already registered" },
                        Data = new Dictionary<string, string[]> {
                        { "Email", new[] { "ایمیل وارد شده قبلاً ثبت شده است" } }
    }
                    });
                }

                // 3. بررسی تکراری نبودن شماره تلفن
                if (!string.IsNullOrWhiteSpace(registerDto.PhoneNumber))
                {
                    var phoneExists = await _context.Accounts
                        .AnyAsync(a => a.phone == registerDto.PhoneNumber);

                    if (phoneExists)
                    {
                        return StatusCode(200, new ApiResponse<object>
                        {
                            Success = false,
                            Message = "شماره تلفن وارد شده قبلاً ثبت شده است",
                            Errors = new List<string> { "Phone number already registered" }
                        });
                    }
                }

                // 4. بررسی نام کاربری تکراری
                if (!string.IsNullOrWhiteSpace(registerDto.Username))
                {
                    var usernameExists = await _context.Accounts
                        .AnyAsync(a => a.userName.ToLower() == registerDto.Username.ToLower());

                    if (usernameExists)
                    {
                        return StatusCode(200, new ApiResponse<object>
                        {
                            Success = false,
                            Message = "نام کاربری وارد شده قبلاً ثبت شده است",
                            Errors = new List<string> { "Username already taken" }
                        });
                    }
                }

                // 5. هش کردن رمز عبور
                // var passwordHash = HashPassword(registerDto.Password);

                // 6. ایجاد حساب کاربری جدید
                var account = new account
                {
                    email = registerDto.Email.ToLower().Trim(),
                    userName = registerDto.Username?.ToLower().Trim(),
                    phone = registerDto.PhoneNumber?.Trim(),
                    passWord = registerDto.Password,
                    firstName = registerDto.FirstName?.Trim(),
                    lastName = registerDto.LastName?.Trim(),
                };

                // 7. ذخیره در دیتابیس
                _context.Accounts.Add(account);
                await _context.SaveChangesAsync();



                // 9. بازگشت نتیجه موفقیت‌آمیز
                var accountDto = MapToAccountDto(account);

                return CreatedAtAction(nameof(GetAccount), new { id = account.id }, new ApiResponse<AccountDto>
                {
                    Success = true,
                    Message = "حساب کاربری با موفقیت ایجاد شد. لطفاً ایمیل خود را تأیید کنید.",
                    Data = accountDto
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


        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            // برای نمونه: ایمیل و پسورد ثابت
            if (_context.Accounts.Any(x=> x.userName == request.userName && x.passWord==request.password))
            {
                var token = _jwtService.GenerateToken(request.userName);

                // ست کردن توکن در HttpOnly Cookie
                HttpContext.Response.Cookies.Append("access_token", token, new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict,
                    Expires = DateTime.UtcNow.AddMinutes(30)
                });

                return StatusCode(200,new LoginResponse
                {
                    Success = true,
                    Message = "ورود با موفقیت انجام شد",
                    Token = token,
                });
            }

            return StatusCode(200,new LoginResponse
            {
                Success = false,
                Message = "کاربری با مشخصات وارد شده پیدا نشد"
            });
        }


        public class ReturnModel
        {
            public string text { get; set; }
            public bool result { get; set; }
        }
        // متد تبدیل به DTO
        private AccountDto MapToAccountDto(account account)
        {
            return new AccountDto
            {
                Id = account.id,
                Email = account.email,
                Username = account.userName,
                PhoneNumber = account.phone,
                FirstName = account.firstName,
                LastName = account.lastName,

            };
        }
    }
}
