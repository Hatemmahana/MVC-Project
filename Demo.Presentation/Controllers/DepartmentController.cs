using BLL.DTOS.DepartmentDTOS.DepartmentDTOS;
using BLL.Services.Interfaces;
using BLL.ViewModels.DepartmentVeiwModel;
using Microsoft.AspNetCore.Mvc;



namespace BLL.Controllers
{
    public class DepartmentController(IDepartmentServices departmentServices,ILogger<DepartmentController> logger,IWebHostEnvironment Env) : Controller
    {
        private readonly IDepartmentServices _departmentServices = departmentServices;
        private readonly ILogger<DepartmentController> _logger = logger;
        private readonly IWebHostEnvironment _Env = Env;


        public IActionResult Index()
        {
            var Department= _departmentServices.GetAllDepartment();
            return View(Department);
        }

        #region Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(CreatedDepartmentDto createDepartmentDto)
        {
            if (ModelState.IsValid)
            {

                //return View(Dept);
                try
                {
                    int Dept = _departmentServices.AddDepartment(createDepartmentDto);
                    if (Dept > 0)
                    {
                        //return View("Index",_departmentService.GetAllDepts());
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "Department Cannot Be Created !");
                        return View(createDepartmentDto);
                        
                    }

                }
                catch (Exception ex)
                {
                    //Development
                    if (_Env.IsDevelopment())
                    {
                        _logger.LogError($"Department Cannot Be Created Because: {ex.Message}");
                    }
                    else
                    {
                        _logger.LogError($"Department Cannot Be Created Because: {ex}");
                        return View("ErrorView");
                    }
                    //Deployment
                }

            }
            return View(createDepartmentDto);

        }
        #endregion

        #region Details
        public IActionResult Details (int? id) 
        {
            if (!id.HasValue) return BadRequest();

            var Department = _departmentServices.GetDeptById(id.Value);
            if(Department is null) return NotFound();
            return View(Department);  
        
        }
        #endregion

        #region Edit 
        [HttpGet]

        public ActionResult Edit(int? id) 
        {
            if (!id.HasValue) return BadRequest();

            var Department = _departmentServices.GetDeptById(id.Value);
            if (Department is null) return NotFound();
            var DepartmentViewModel = new DepartmentEditVeiwModel()
            {
                Code = Department.Code,
                Name = Department.Name,
                Description = Department.Description,
                DateOfCReation = Department.DateOfCReation,

            };
            return View(DepartmentViewModel);
            
        }
        [HttpPost]
        public IActionResult Edit([FromRoute] int? id, DepartmentEditVeiwModel updatedDepartmentVM)
        {
            if (ModelState.IsValid)
            {

                //return View(Dept);
                try
                {
                    if (!id.HasValue) return BadRequest();
                    var UpdatedDeptDto = new UpdatedDepartmentDto()
                    {
                        Id = id.Value,
                        Code = updatedDepartmentVM.Code,
                        Name = updatedDepartmentVM.Name,
                        Description = updatedDepartmentVM.Description,
                        DateOfCReation = updatedDepartmentVM.DateOfCReation
                    };
                    int Dept = _departmentServices.UpdateDepartment(UpdatedDeptDto);
                    if (Dept > 0)
                    {
                        //return View("Index",_departmentService.GetAllDepts());
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "Department Cannot Be Updated !");
                    }

                }
                catch (Exception ex)
                {
                    //Development
                    if (_Env.IsDevelopment())
                    {
                        _logger.LogError($"Department Cannot Be Updated Because: {ex.Message}");
                    }
                    else
                    {
                        _logger.LogError($"Department Cannot Be Updated Because: {ex}");
                        return View("ErrorView", ex);

                    }
                    //Deployment
                }

            }
            return View(updatedDepartmentVM);

        }

        #endregion

        #region Delete
        //[HttpGet]

        //public IActionResult Delete(int? id)
        //{
        //    if (!id.HasValue)return BadRequest();//400 
        //    var Dept = _departmentService.GetDeptById(id.Value);
        //    if (Dept is null) return NotFound();
        //    return View(Dept);
        ///}
        [HttpPost]
        public IActionResult Delete(int id) 
        {
            if (id == 0) return BadRequest();
            try
            {
                bool IsDeleted = _departmentServices.RemoveDepartment(id);
                if (IsDeleted)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Department Cannot Be Deleted !!");
                }
            }
            catch (Exception ex)
            {
                if (_Env.IsDevelopment())
                {
                    _logger.LogError($"Department Cannot Be Updated Because: {ex.Message}");
                }
                else
                {
                    _logger.LogError($"Department Cannot Be Updated Because: {ex}");
                    return View("ErrorView", ex);
                }
                //Deployment
            }
            return RedirectToAction("Delete", new { id });
        }

        #endregion



    }
}
