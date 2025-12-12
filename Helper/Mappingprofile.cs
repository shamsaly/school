using AutoMapper;
using School_S6.DTO;
using School_S6.Model;

namespace School_S6.Helper
{
    public class Mappingprofile:Profile
    {
        public Mappingprofile()
        {
            CreateMap<SubjectCreateDto, Subject>();
            CreateMap<Student, StudentReturnDto>();
            CreateMap<Teacher, TeacherReturnDto>()
                .ForMember(d => d.Studentsdto,
                o => o.MapFrom(s => s.Students))
                .ForMember(d=>d.Subjectname,
                o=>o.MapFrom(s=>s.Subject.Name));


            CreateMap<TeacherCreateDto, Teacher>();



            CreateMap<LaptopCreateDto, Laptop>(); 
        
            CreateMap<StudentCreateDto, Student>().
                ForMember(d => d.Teachers, o => o.Ignore());




            CreateMap< Laptop, LaptopCreateDto>();

            CreateMap<Teacher, TeacherwithStudentDto>()
            .ForMember(d => d.Subjectname, o => o.MapFrom(s => s.Subject.Name));

            CreateMap<Student, StudentReturnallDto>()
                .ForMember(d => d.Teachersdto, o => o.MapFrom(s => s.Teachers));
        
        }
    }
}
