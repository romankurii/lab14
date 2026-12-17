namespace lab14.Models
{
    public class Quiztask
    {
        public int Id { get; set; }

        public string QuizQuestion { get; set; } = string.Empty;

        public string QuizAnswer { get; set; } = string.Empty;

        public Quiztask()
        {
        }
    }
}