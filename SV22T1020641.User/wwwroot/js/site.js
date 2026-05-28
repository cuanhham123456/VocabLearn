// Flashcard flip
function flipCard() {
    document.querySelector('.flashcard')?.classList.toggle('flipped');
}

// Auto-dismiss alerts
setTimeout(function () {
    $('.alert-dismissible').fadeOut('slow');
}, 5000);

// Quiz answer selection
function selectAnswer(element, isCorrect) {
    const options = document.querySelectorAll('.quiz-option');
    options.forEach(opt => {
        opt.style.pointerEvents = 'none';
        if (opt.dataset.correct === 'true') {
            opt.classList.add('correct-answer');
        }
    });

    if (isCorrect) {
        element.classList.add('selected-correct');
    } else {
        element.classList.add('selected-wrong');
    }
}

// Difficulty rating
function setDifficulty(level, vocabId) {
    $.post('/Vocabulary/SetDifficulty', { vocabularyId: vocabId, difficultyLevel: level }, function () {
        showToast('Đã đánh dấu mức độ khó!');
    });
}

function showToast(message) {
    const toast = $('<div class="alert alert-success position-fixed" style="top: 20px; right: 20px; z-index: 9999;">' + message + '</div>');
    $('body').append(toast);
    setTimeout(() => toast.fadeOut(() => toast.remove()), 2000);
}
