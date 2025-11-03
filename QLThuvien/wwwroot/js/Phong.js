// --- Modal Handling ---

// Function to open a modal by its ID
function openModal(modalId) {
    const modal = document.getElementById(modalId);
    if (modal) {
        modal.classList.add('active');
        // Prevent background scrolling when modal is open
        document.body.style.overflow = 'hidden';
    }
}

// Function to close a modal by its ID
function closeModal(modalId) {
    const modal = document.getElementById(modalId);
    if (modal) {
        modal.classList.remove('active');
        // Allow background scrolling again
        document.body.style.overflow = '';
    }
}

// Function to close modal when clicking on the overlay (background)
function closeModalWithOverlay(event, modalId) {
    // Check if the click was directly on the overlay (event.target)
    if (event.target.id === modalId) {
        closeModal(modalId);
    }
}

// --- Time Suggestion ---

// Function to calculate and suggest end time (+1 hour from start time)
function suggestEndTime(startTimeInput) {
    const endTimeInput = document.querySelector(startTimeInput.dataset.targetEnd);
    if (!endTimeInput || !startTimeInput.value) {
        return; // Exit if end time input not found or start time is empty
    }

    try {
        const startTime = startTimeInput.value; // "HH:mm" format
        const [hours, minutes] = startTime.split(':').map(Number);

        // Create a date object to handle time calculations easily
        const date = new Date();
        date.setHours(hours, minutes, 0, 0);

        // Add 1 hour
        date.setHours(date.getHours() + 1);

        // Format the new time back to "HH:mm"
        const endHours = String(date.getHours()).padStart(2, '0');
        const endMinutes = String(date.getMinutes()).padStart(2, '0');
        const suggestedEndTime = `${endHours}:${endMinutes}`;

        // Set the suggested time in the end time input
        // Only suggest if the end time is currently empty or if the start time changed significantly
        if (!endTimeInput.value || endTimeInput.value !== suggestedEndTime) {
            // Check against max time
            if (suggestedEndTime <= endTimeInput.max) {
                endTimeInput.value = suggestedEndTime;
            } else {
                endTimeInput.value = endTimeInput.max; // Set to max if suggestion exceeds it
            }
        }
    } catch (error) {
        console.error("Error suggesting end time:", error);
        // Optionally clear the end time if start time is invalid
        // endTimeInput.value = '';
    }
}

// Add event listeners to all start time inputs when the page loads
document.addEventListener('DOMContentLoaded', function () {
    const startTimeInputs = document.querySelectorAll('.time-start');
    startTimeInputs.forEach(input => {
        // Suggest end time when the start time changes
        input.addEventListener('change', function () {
            suggestEndTime(this);
        });
        // Also suggest when the input receives focus and has a value
        input.addEventListener('focus', function () {
            if (this.value) {
                suggestEndTime(this);
            }
        });
    });

    // Close modals with Escape key
    document.addEventListener('keydown', function (event) {
        if (event.key === "Escape") {
            const activeModals = document.querySelectorAll('.modal-overlay.active');
            activeModals.forEach(modal => closeModal(modal.id));
        }
    });
});

