using InfoSoftAbstraction.IService;
using InfoSoftModel;
using InfoSoftService;
using Microsoft.AspNetCore.Mvc;

namespace InfoSoftCrudExpression.Areas.Admin.ApiController
{
    [Area("Admin")]
    [Route("api/Admin/[controller]")]
    [ApiController]
    public class StudentApiController : ControllerBase
    {
        private readonly IStudentService _studentService;
        public StudentApiController(IStudentService studentService)
        {
            _studentService = studentService;
        }


        [HttpGet("GetStudentReg")]

        public async Task<IActionResult> GetStudentReg()
        {
            try
            {
                var roles = await _studentService.GetStudentReg();

                if (roles == null)
                {
                    return NotFound(new { success = false, message = "No roles found" });
                }

                return Ok(roles); // Agar plain list chahiye
                // return Ok(new { success = true, data = roles });  // Agar wrapper chahiye
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpGet("GetStudentId")]
        //public async Task<StudentRegModel> GetStudentById(int Id)
        //{
        //    try
        //    {
        //        var users = await _studentService.GetStudentById(Id);
        //        if (users == null)
        //            return NotFound(new { success = false, message = "No users found for this role" });

        //            return Ok(new { success = true, data = users, message = " Student fetched successfully" });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new { success = false, message = ex.Message });
        //    }
        //}
        public async Task<IActionResult> GetStudentById(int Id)
        {
            try
            {
                var users = await _studentService.GetStudentById(Id);

                if (users == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "No users found for this role"
                    });
                }

                return Ok(new
                {
                    success = true,
                    data = users,
                    message = "Student fetched successfully"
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

        [HttpPost("Save")]
        public async Task<IActionResult> Save([FromForm] StudentRegModel student)
        {
            try
            {
                if (student == null)
                    return BadRequest(new { message = "Role data is required." });
                string fileName = await GetFile(student.Profilepicture);
                student.ProfilepicturePath = fileName;
                
                var result = await _studentService.AddStudent(student);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = "An error occurred while saving the department.",
                    details = ex.Message
                });
            }
        }

        public static async Task<string>GetFile(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return string.Empty;

            // Original File Name
            string fileName = file.FileName;

            // Folder Path
            string folderPath = Path.Combine(Directory.GetCurrentDirectory(),
                                             "wwwroot",
                                             "Images","ProfileImage");

            // Create Folder if not exists
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            // Full Path
            string filePath = Path.Combine(folderPath, fileName);

            // Save File
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return fileName;
        }

        ////[HttpGet("AssignRoles")]
        //////public async Task<IActionResult> AssignRoles(RolesModel roles)
        //{
        //    try
        //    {
        //        var role = await _roleService.AssignRoles(roles);

        //        if (role == null)
        //        {
        //            return NotFound(new { success = false, message = "No roles found" });
        //        }

        //        return Ok(roles); // Agar plain list chahiye
        //        // return Ok(new { success = true, data = roles });  // Agar wrapper chahiye
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new { success = false, message = ex.Message });
        //    }
        //}


        [HttpPost("DeleteStudentById")]
        public async Task<IActionResult> DeleteStudentById([FromForm] int id)
        {
            if (id <= 0)
                return BadRequest(new { success = false, message = "Invalid ID." });

            var result = await _studentService.DeleteStudentById(id);
            if (result == null || !result.Success)
                return NotFound(new { success = false, message = result?.Message ?? "Not found." });

            return Ok(result);
        }
    }
}
