namespace WebAPI_intro.Controllers
{
    public class Student
    {
        public string Name;
        public string Course;
        public int KnowledgeLevel;



        public Student(string name, string course, int knowledgeLevel)
        {
            Name = name;
            Course = course;
            KnowledgeLevel = knowledgeLevel;
        }

        public void Study()
        {
            KnowledgeLevel += 5;
        }

        public void AskQuestion()
        {
            KnowledgeLevel += 2;
        }

        public string RespondToLecture()
        {
            return "I understand!";
        }
    }
}
