using AutoMapper;
using CourseAPI.Models;
using CourseAPI.Models.DTOs.Students;
using CourseAPI.Models.DTOs.Courses;
using CourseAPI.Models.DTOs.Teachers;
using CourseAPI.Models.DTOs.Enrollments;



namespace CourseAPI.Mappings
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            // Student mappings
            CreateMap<Student, StudentReadDto>();
            CreateMap<StudentCreateDto, Student>();
            CreateMap<StudentUpdateDto, Student>();

            // Course mappings
            CreateMap<Course, CourseReadDto>()
                .ForMember(dest => dest.TeacherName, opt => opt.MapFrom(src => src.Teacher.FullName));

            CreateMap<CourseCreateDto, Course>();
            CreateMap<CourseUpdateDto, Course>();
            // Teacher mappings
            CreateMap<Teacher, TeacherReadDto>();
            CreateMap<TeacherCreateDto, Teacher>();
            CreateMap<TeacherUpdateDto, Teacher>();
            // Enrollment mappings
            CreateMap<Enrollment, EnrollmentReadDto>()
                .ForMember(dest => dest.StudentName, opt => opt.MapFrom(src => src.Student.FullName))
                .ForMember(dest => dest.CourseTitle, opt => opt.MapFrom(src => src.Course.Title));

            CreateMap<EnrollmentCreateDto, Enrollment>();
            CreateMap<EnrollmentUpdateDto, Enrollment>();


        }
    }
}