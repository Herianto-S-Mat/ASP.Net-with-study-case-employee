// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

function logErrorToMonitor(errorMessage) {
    const errorLogContainer = document.getElementById('errorLogContainer');
    const errorMonitor = document.getElementById('errorLogMonitor');
    if (errorMonitor && errorLogContainer) {
        errorLogContainer.classList.remove('d-none'); // Show the container

        const timestamp = new Date().toLocaleTimeString();
        const errorEntry = document.createElement('p');
        errorEntry.innerHTML = `<strong>[${timestamp}]</strong> ${errorMessage}`;
        errorMonitor.appendChild(errorEntry);
        errorMonitor.scrollTop = errorMonitor.scrollHeight; // Scroll to bottom
    }
}

function clearErrorLogMonitor() {
    const errorLogContainer = document.getElementById('errorLogContainer');
    const errorMonitor = document.getElementById('errorLogMonitor');
    if (errorMonitor && errorLogContainer) {
        errorMonitor.innerHTML = ''; // Clear content
        errorLogContainer.classList.add('d-none'); // Hide the container
    }
}

// Attach event listener to the clear button
document.addEventListener('DOMContentLoaded', function() {
    const clearButton = document.getElementById('clearErrorLog');
    if (clearButton) {
        clearButton.addEventListener('click', clearErrorLogMonitor);
    }
});