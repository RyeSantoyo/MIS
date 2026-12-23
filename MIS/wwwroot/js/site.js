// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
function formatDate(date) {

    date = new Date(date);
    // Get month, day, and year components from the date
    const month = (date.getMonth() + 1).toString().padStart(2, '0'); // Months are zero-based, so we add 1
    const day = date.getDate().toString().padStart(2, '0');
    const year = date.getFullYear().toString();

    // Concatenate the components with slashes
  //  return ${ month } /${day}/${ year };
}

// Function to format date from "mm-dd-yyyy" to "yyyy-mm-dd"
function formatDateYY(inputDate) {
    //make it a value that can be used in the input field type date
    let formattedDate = new Date(inputDate);
    let year = formattedDate.getFullYear();
    let month = (1 + formattedDate.getMonth()).toString().padStart(2, '0');
    let day = formattedDate.getDate().toString().padStart(2, '0');
    //return ${ year } -${ month } -${ day };
}
const svgleft = '<i class="fa-solid fa-arrow-left fa-xl" style="color: #e20808;"></i>'
const svgright = '<i class="fa-solid fa-arrow-right"></i>'
const svgedit = '<i class="fa-regular fa-pen-to-square fa-xl" style="color: #1e69eb;"></i>'
const svgeditlg = '<i class="fa-regular fa-pen-to-square fa-lg" style="color: #1e69eb;"></i>'
const svgdellg = '<i class="fa-regular fa-trash-can fa-lg" style="color: #e20808;"></i>'


const svgdel = '<i class="fa-regular fa-trash-can fa-xl" style="color: #e20808;"></i>'
const svgadd2 = '<i class="fa-solid fa-plus" style="color: #3bc431;"></i>'
const svgadd = '<i class="fa-regular fa-square-plus" style="color: #24ad1a;"></i>'
const svglink = '<i class="fa-solid fa-link"></i>'
const svgrefresh = '<i class="fa-solid fa-arrows-rotate fa-xl" style="color: #7a4fc9;"></i>'
const svgprint = '<i class="fa-solid fa-print fa-xl"></i>'
const svglock = '<i class="fa-regular fa-bookmark fa-xl" style="color: #157543;"></i>'
const svgcancel = '<i class="fa-regular fa-rectangle-xmark fa-xl" style="color: #e20808;" ></i> '
const svgapproved = '<i class="fa-regular fa-square-check fa-xl" style="color: #3bc431;"></i>'