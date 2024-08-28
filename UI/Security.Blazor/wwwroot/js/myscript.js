
//prayer timings js started
function renderjQueryComponents() {
    $('select').selectpicker();
}
function NewChat() {
    $("#chatList").addClass('d-none');
    $("#newChat").removeClass('d-none');
}
function ChatList() {
    $("#chatList").removeClass('d-none');
    $("#newChat").addClass('d-none');
}
function DailyActive() {
    $("#daily").removeClass('d-none');
    $("#jumma").addClass('d-none');
}
function JummaActive() {
    $("#daily").addClass('d-none');
    $("#jumma").removeClass('d-none');
}

function CalculateTime() {
    $(event.target).html(`<i class="fa fa-spinner fa-pulse fa-3x fa-fw"></i>`);
    const method = parseInt($("#calcuMethods").val());
    const latitudeAdjustmentMethod = parseInt($("#methodName").val());
    const school = parseInt($("#schoolOfThoughts").val());
    var today = new Date();
    var day = String(today.getDate()).padStart(2, '0');
    var month = String(today.getMonth() + 1).padStart(2, '0');
    var year = today.getFullYear();
    var formattedDate = day + '-' + month + '-' + year;
    const city = "islamabad";
    const country = "pakistan"
    var url = "http://api.aladhan.com/v1/timingsByCity/" + formattedDate + "?city=" + city + "&country=" + country + "&method=" + method + "&school=" + school + "&latitudeAdjustmentMethod=" + latitudeAdjustmentMethod;
    var settings = {
        "url": url,
        "method": "GET",
        "timeout": 0,
    };

    //prayer timings js started
    $.ajax(settings).done(function (response) {
        //   console.log(response);
        if (response.code == 200) {
            const timings = response.data.timings;
            $("#calcutedTimings").html(`<tr style="text-align:center">
              <td>${timings.Fajr}</td>
              <td>${timings.Sunrise}</td>
              <td>${timings.Dhuhr}</td>
              <td>${timings.Asr}</td>
              <td>${timings.Maghrib}</td>
              <td>${timings.Isha}</td>
          </tr>`)
            $("#generateBtn").html('Generate');
        } else {
            alert("Can Not Get Response")
        }
    });
}

function toggleSidebar(sidebar, topnavbar) {
    const navbar = document.getElementById(topnavbar);
    const sidebarEl = document.getElementById(sidebar);

    // Retrieve the sidebar state from localStorage if it exists
    const isSidebarVisible = localStorage.getItem('isSidebarVisible') === 'true';

    // Update the UI to reflect the current sidebar state
    if (isSidebarVisible) {
        navbar.classList.add('sidebar');
        sidebarEl.classList.add('d-block');
    } else {
        navbar.classList.remove('sidebar');
        sidebarEl.classList.remove('d-block');
    }

    // Save the new sidebar state in localStorage
    localStorage.setItem('isSidebarVisible', !isSidebarVisible);
}



function toggleCheckboxes() {
    const checkboxes = document.querySelectorAll('input[type="checkbox"]');
    for (let i = 0; i < checkboxes.length; i++) {
        if (checkboxes[i].classList.contains('present')) {
            const siblings = Array.from(checkboxes[i].parentNode.parentNode.querySelectorAll('input[type="checkbox"]:not(.present):not(.late)'));
            for (let j = 0; j < siblings.length; j++) {
                if (checkboxes[i].checked) {
                    siblings[j].disabled = true;
                    siblings[j].checked = false;
                } else {
                    siblings[j].disabled = false;
                }
            }
        } else if (checkboxes[i].classList.contains('sick')) {
            const siblings = Array.from(checkboxes[i].parentNode.parentNode.querySelectorAll('input[type="checkbox"]:not(.sick)'));
            for (let j = 0; j < siblings.length; j++) {
                if (checkboxes[i].checked) {
                    siblings[j].disabled = true;
                    siblings[j].checked = false;
                } else {
                    siblings[j].disabled = false;
                }
            }
        }
    }
}



function filterTable() {
    const input = document.getElementById('myInput');
    const filter = input.value.toLowerCase();
    const rows = document.getElementById('myTable').getElementsByTagName('tr');
    let matchFound = false;

    for (let i = 0; i < rows.length; i++) {
        const row = rows[i];
        const text = row.textContent.toLowerCase();
        if (text.includes(filter)) {
            row.style.display = '';
            matchFound = true;
        } else {
            row.style.display = 'none';
        }
    }

    const noMatchFound = document.getElementById('noMatchFound');
    if (!matchFound) {
        noMatchFound.style.display = '';
    } else {
        noMatchFound.style.display = 'none';
    }
}

document.addEventListener('input', filterTable);

function filterModalsTable() {
    const input = document.getElementById('modalInput');
    const filter = input.value.toLowerCase();
    const rows = document.getElementById('modalTable').getElementsByTagName('tr');
    let matchFound = false;

    for (let i = 0; i < rows.length; i++) {
        const row = rows[i];
        const text = row.textContent.toLowerCase();
        if (text.includes(filter)) {
            row.style.display = '';
            matchFound = true;
        } else {
            row.style.display = 'none';
        }
    }

    const noMatchFound = document.getElementById('nullMatchFound');
    if (!matchFound) {
        noMatchFound.style.display = '';
    } else {
        noMatchFound.style.display = 'none';
    }
}

document.addEventListener('input', filterModalsTable);


function searchCards() {
    var input, filter, cards, cardContainer, cardTitle, cardText, i;
    input = document.getElementById("searchInput");
    filter = input.value.toUpperCase();
    cardContainer = document.getElementById("cardContainer");
    cards = cardContainer.getElementsByClassName("card");

    // Loop through all cards, and hide those who don't match the search query
    for (i = 0; i < cards.length; i++) {
        cardTitle = cards[i].querySelector(".card-title");
        cardText = cards[i].querySelectorAll(".card-text");
        if (cardTitle.innerText.toUpperCase().indexOf(filter) > -1) {
            cards[i].style.display = "";
        } else {
            var showCard = false;
            for (var j = 0; j < cardText.length; j++) {
                if (cardText[j].innerText.toUpperCase().indexOf(filter) > -1) {
                    showCard = true;
                    break;
                }
            }
            if (showCard) {
                cards[i].style.display = "";
            } else {
                cards[i].style.display = "none";
            }
        }
    }
}


function searchCards2() {
    // Get the input value
    var input = document.getElementById("searchInput2").value.toLowerCase();

    // Get all the cards
    var cards = document.getElementById("cardContainer2").getElementsByClassName("card");

    // Loop through each card
    for (var i = 0; i < cards.length; i++) {
        var card = cards[i];

        // Get the card title and text
        var title = card.getElementsByClassName("card-title")[0].innerHTML.toLowerCase();
        var text = card.getElementsByClassName("card-text")[3].innerHTML.toLowerCase();

        // Check if the input value matches the title or text
        if (title.indexOf(input) > -1 || text.indexOf(input) > -1) {
            // If there's a match, display the card
            card.style.display = "";
        } else {
            // If there's no match, hide the card
            card.style.display = "none";
        }
    }
}

function OpenBootstrapPopup() {
    // Show the modal using jQuery
    $('#generatecodemodal').modal('show');
}

function CloseBootstrapPopup() {
    // Show the modal using jQuery
    $('#generatecodemodal').modal('hide');
}

function CopyClipboard() {
    try {
        var copyText = document.getElementById("myClipboard").innerText;

        navigator.clipboard.writeText(copyText).then(function () {
            /* alert("Code Copied And Saved: " + copyText);*/

        }).catch(function (error) {
            alert("Copy failed: " + error);
        });
    } catch (error) {
        alert("Copy failed: " + error);
    }
}

