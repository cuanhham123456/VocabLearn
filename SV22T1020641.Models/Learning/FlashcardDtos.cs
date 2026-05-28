using System;

namespace SV22T1020641.Models.Learning
{
    /// <summary>
    /// DTO sent from client to report a flashcard answer result.
    /// </summary>
    public class FlashcardResultDto
    {
        public int VocabularyId { get; set; }
        public bool IsCorrect { get; set; }
    }

    /// <summary>
    /// DTO sent from client to mark a vocabulary as mastered / learning from flashcard UI.
    /// </summary>
    public class FlashcardMasterDto
    {
        public int VocabularyId { get; set; }
        public bool IsMastered { get; set; }
    }
}