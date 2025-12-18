namespace Pomelo.Domain.Entities
{
    public enum WedgeStatus
    {
        Backlog,     // existuje, ale neřeší se
        Ready,       // připraveno ke zpracování
        InProgress,  // rozpracováno
        Review,      // kontrola / review
        Done,        // hotovo
        Blocked      // dočasně zablokováno
    }
}
