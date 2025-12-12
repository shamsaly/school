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
    public class StudentsController : ControllerBase
    {
        private readonly IgenericRepository<Student> studentrepo;
        private readonly IgenericRepository<Teacher> teacherrepo;
        private readonly IMapper mapper;

        public StudentsController(IgenericRepository<Student>studentrepo,IgenericRepository<Teacher>teacherrepo,IMapper mapper)
        {
            this.studentrepo = studentrepo;
            this.teacherrepo = teacherrepo;
            this.mapper = mapper;
        }

        [HttpPost]
        public async Task<ActionResult> addstudent(StudentCreateDto dto)
        {

            if (!ModelState.IsValid) {
                return BadRequest(ModelState);
                    }

            var Student = mapper.Map<StudentCreateDto,Student>(dto);

            if (dto.ids == null)
            {
                return NotFound("teacher id not found");
            }
            else
            {
                foreach (var id in dto.ids) {

                    var spec = new Teacherwithrelateddata(id);
                    var teacher = await teacherrepo.GEtbyidWithSPec(spec);

                    if (teacher == null)
                    {
                        return NotFound("not found teacher");
                    }
                    else
                    {
                         Student.Teachers.Add(teacher);

                    }
                
                
                
                }


            }



            await studentrepo.AddItem(Student);
            return Ok("Done");

        }



        [HttpGet]
        public async Task<ActionResult> getall()
        {
            var spec =new StudentSpec();    
            var students=await studentrepo.GEtAllWithSPec(spec);
            var studentdto = mapper.Map<IEnumerable< Student>,IEnumerable< StudentReturnallDto>>(students);
            return Ok(studentdto);
        }

        //[HttpPut("{id}")]
        //public async Task<ActionResult> updatestudent(int id ,StudentCreateDto dto)
        //{
        //    var spec=new StudentSpec(id);
        //    var studentreturn =await studentrepo.GEtbyidWithSPec(spec);
        //    if (studentreturn == null)
        //    {
        //        return NotFound("student id not found");
        //    }
        //    mapper.Map(dto, studentreturn);

        //    if (dto.ids == null)
        //    {
        //        dto.ids = null;
        //    }
        //    else
        //    {

        //        studentreturn.Teachers = new List<Teacher>();
        //        foreach (var i in dto.ids)
        //        {

        //            var specs = new Teacherwithrelateddata(i);
        //            var teacher = await teacherrepo.GEtbyidWithSPec(specs);

        //            if (teacher != null)
        //            {
        //                studentreturn.Teachers.Add(teacher);
        //            }


        //        }



        //    }



        //    await studentrepo.Update(studentreturn);


        //    return Ok("Done");
        //}


        [HttpPut("{id}")]

        public async Task<ActionResult> updatestudent(int id ,StudentCreateDto dto)
        {
            var spec=new StudentSpec(id);
            var student = await studentrepo.GEtbyidWithSPec(spec);

            if (student == null)
            {
                return NotFound("student not found");

            }

            mapper.Map(dto, student);

            student.Teachers = new List<Teacher>();
            if (dto.ids != null)
            {

                foreach(var teacherid in dto.ids)
                {

                    var Tspec = new Teacherwithrelateddata(teacherid);
                    var teacher = await teacherrepo.GEtbyidWithSPec(Tspec);

                    if (teacher != null)
                    {
                        student.Teachers.Add(teacher);
                    }


                }



            }



            await studentrepo.Update(student);  
            return Ok("Done");




        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> deletestudent(int id )
        {

            var spec = new StudentSpec(id);

            var student = await studentrepo.GEtbyidWithSPec(spec);
            if (student == null)
            {
                return NotFound("student not found");

            }

             await  studentrepo.RemoveItem(student);

            return Ok("Done");

        }
         
    }
}
