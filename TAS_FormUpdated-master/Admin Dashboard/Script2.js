// Pagination
const itemsPerPage = 5;
const submissionList = document.getElementById('submissionList');
const allItems = Array.from(submissionList.querySelectorAll('.submission-item'));

function goToPage(pageNumber) {
    const startIndex = (pageNumber - 1) * itemsPerPage;
    const endIndex = startIndex + itemsPerPage;

    // Hide all items
    allItems.forEach(item => item.style.display = 'none');

    // Show items for the selected page
    allItems.slice(startIndex, endIndex).forEach(item => item.style.display = 'block');

    // Update active button
    document.querySelectorAll('.pagination-btn').forEach(btn => btn.classList.remove('active'));
    document.querySelector(.pagination-btn[onclick="goToPage(${pageNumber})"]).classList.add('active');
}

// Initialize with page 1
goToPage(1);
