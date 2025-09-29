using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using crud.Models;
using Microsoft.EntityFrameworkCore;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Linq;
using Microsoft.AspNetCore.Authorization;
using crud.Helper;

namespace crud.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly TaskContext _context;
        private readonly JwtToken _jwtToken;

        public AuthController(TaskContext context, JwtToken jwtToken)
        {
            _context = context;
            _jwtToken = jwtToken;
            
        }
        [AllowAnonymous]
        [HttpPost("SignIn")]
        public async Task<IActionResult> SignIn(SignInModel Model)
        {
            Response response = new Response(); 
            try
            {
                var user = await _context.Users
                    .Where(u => u.Email == Model.Email && u.Password == Model.Password)
                    .Include(u => u.GenderNavigation)
                    .ToListAsync();
                if (user.Count == 0)
                {
                    response.Message = "Invalid User";
                    return Ok(response); 
                }
                var result = user.Select(u => new
                {
                    u.Id,
                    u.Name,
                    u.Email,
                    u.Password,
                    Gender = u.GenderNavigation?.Name
                }).ToList();
                var tokenString = _jwtToken.GenerateJSONWebToken(Model);
                response.IsSuccess = true;
                response.Message = "User validated successfully";
                response.Data = new{ User= result, Token = tokenString};
                return Ok(response); 
            }
            catch (Exception ex)
            {
                response.Message = ex.ToString();
                return Ok(response); 
            }
        }

        [AllowAnonymous]
        [HttpPost("SignUp")]
        public async Task<IActionResult> SignUp([FromBody] User user)
        {
            Response response = new Response();
            try
            {
                var Existuser = _context.Users.AsNoTracking().Where(u => u.Email == user.Email).ToList();
                if (Existuser.Count == 0)
                {
                    await _context.Users.AddAsync(user);
                    var data = await _context.SaveChangesAsync();
                    response.IsSuccess = true;
                    response.Message = "User created successfully";
                    response.Data = data;
                    return Ok(response); 
                }
                response.Message = "User already exist with this email";
                return Ok(response); 
            }
            catch (Exception ex)
            {
                response.Message = ex.ToString();
                return Ok(response);
            }
        }

        [Authorize]
        [HttpGet("ListUsers")]
        public async Task<IActionResult> ListUser()
        {
            Response response = new Response();
            var data = await _context.Users
                .AsNoTracking()
                .Include(u => u.GenderNavigation)
                .Where(u => u.IsDeleted == false)
                .ToListAsync();
            if (data.Count > 0)
            {
                var result = data.Select(u => new
                {
                    u.Id,
                    u.Name,
                    u.Email,
                    Gender = u.GenderNavigation?.Name,
                    u.ProfileImage
                }).ToList();
                response.IsSuccess = true;
                response.Message = "Data fetched successfully";
                response.Data = result;
            }
            return Ok(response); 
        }

        [Authorize]
        [HttpPost("GetUserById")]
        public async Task<IActionResult> GerUserById(GetUserModel Model)
        {
            Response response = new Response();
            try
            {
                var data = await _context.Users
                    .Where(u => u.IsDeleted == false && u.Id == Model.Id)
                    .Include(u => u.GenderNavigation)
                    .FirstOrDefaultAsync();
                if (data != null)
                {
                    response.IsSuccess = true;
                    response.Message = "Data fetched successfully";
                    response.Data = new
                    {
                        data.Id,
                        data.Name,
                        Gender = data.GenderNavigation?.Name,
                        data.Email
                    };
                    return Ok(response); // Fix: Return IActionResult instead of Response
                }
                response.Message = "Not Found";
                return Ok(response); // Fix: Return IActionResult instead of Response
            }
            catch (Exception ex)
            {
                response.Message = ex.ToString();
                return Ok(response); // Fix: Return IActionResult instead of Response
            }
        }

        [Authorize]
        [HttpPatch("UpdateUserInfo")]
        public async Task<IActionResult> UpdateUserInfo(UserUpdateModel? Model)
        {
            Response response = new Response();
            try
            {
                var user = await _context.Users.FindAsync(Model.Id);
                if (user == null)
                {
                    response.IsSuccess = false;
                    response.Message = "User not found.";
                    return Ok(response); 
                }

                // Update only the provided fields
                if (Model.Name != null)
                    user.Name = Model.Name;

                if (Model.Email != null)
                    user.Email = Model.Email;

                if (Model.Gender != null)
                    user.Gender = Model.Gender;

                if (Model.Password != null)
                    user.Password = Model.Password;

                if (Model.IsDeleted != null)
                    user.IsDeleted = Model.IsDeleted;

                if (Model.ProfileImage != null)
                    user.ProfileImage = Model.ProfileImage;

                await _context.SaveChangesAsync();

                response.IsSuccess = true;
                response.Message = "User updated successfully.";
                response.Data = user;
                return Ok(response); 
            }
            catch (Exception ex)
            {
                response.Message = ex.ToString();
                return Ok(response); 
            }
        }

    }
}
