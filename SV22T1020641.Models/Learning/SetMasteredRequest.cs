namespace SV22T1020641.Models.Learning
{
    /// <summary>
    /// Request DTO for flashcard mastered updates (moved from controller).
    /// </summary>
    public class SetMasteredRequest
    {
        public int VocabularyId { get; set; }
        public bool IsMastered { get; set; }
    }
}