using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using School_S6.DTO;
using School_S6.Generic;
using School_S6.Model;

namespace School_S6.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubjectsController : ControllerBase
    {
        private readonly IgenericRepository<Subject> subjectrepo;
        private readonly IMapper mapper;

        public SubjectsController(IgenericRepository<Subject>subjectrepo,IMapper mapper)
        {
            this.subjectrepo = subjectrepo;
            this.mapper = mapper;
        }

        [HttpPost]
        public async Task<ActionResult> addsubject(SubjectCreateDto dto)
        {

            var Subject = mapper.Map<SubjectCreateDto, Subject>(dto);
            await subjectrepo.AddItem(Subject);
            return Ok("Done");

        }

    }
}
