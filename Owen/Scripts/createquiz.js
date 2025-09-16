function saveQuiz() {
    // Disable button and show saving
    var button = document.getElementById('<%= btnSaveQuiz.ClientID %>');
    button.disabled = true;
    button.value = 'Saving...';
    
    // Allow the AJAX postback to happen
    return true;
}