using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using School_S6.DTO;
using School_S6.Generic;
using School_S6.Model;
using School_S6.Specifications;

namespace School_S6.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeacherController : ControllerBase
    {
        private readonly IgenericRepository<Teacher> teacherrepo;
        private readonly IgenericRepository<Subject> subjectrepo;
        private readonly IMapper mapper;

        public TeacherController(IgenericRepository<Teacher> teacherrepo,IgenericRepository<Subject>subjectrepo, IMapper mapper)
        {
            this.teacherrepo = teacherrepo;
            this.subjectrepo = subjectrepo;
            this.mapper = mapper;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> getbyid(int id)
        {
            var spec=new Teacherwithrelateddata(id);
            var teacher = await teacherrepo.GEtbyidWithSPec(spec);
       var teacherdto=mapper.Map<Teacher,TeacherReturnDto>(teacher);

            return Ok(teacherdto);
        }



        [HttpPost]
        public async Task<ActionResult> addteacher(TeacherCreateDto dto)
        {
            var Teacher = mapper.Map<TeacherCreateDto, Teacher>(dto);

            var spec = new SubjectSpecifications(dto.SubjectId);
            var subjectreturn = await subjectrepo.GEtbyidWithSPec(spec);
            if (subjectreturn != null)
            {
                Teacher.Subject = subjectreturn;
            }
            else {
                return NotFound("id not found");
            }


            await teacherrepo.AddItem(Teacher);
            return Ok("Done");


        }


    }
}
