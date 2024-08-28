
function toggleMyAccomodationFilters() {
    var gridfiltersColumn = document.getElementById("gridfiltersColumn");
    var mainColumn = document.getElementById("gridColumn");

    if (gridfiltersColumn.style.display === "none") {
        // Filters are currently hidden, show them
        gridfiltersColumn.style.display = "block";
        gridColumn.classList.remove("col-md-12");
        gridColumn.classList.add("col-md-10");
        // You may need to adjust the number of cards displayed depending on your requirements
        var cards = document.getElementsByClassName("mcard");
        for (var i = 0; i < cards.length; i++) {
            cards[i].classList.remove("col-lg-3");
            cards[i].classList.add("col-lg-4");
        }
    } else {
        // Filters are currently shown, hide them
        gridfiltersColumn.style.display = "none";
        gridColumn.classList.remove("col-md-10");
        gridColumn.classList.add("col-md-12");
        var cards = document.getElementsByClassName("mcard");
        for (var i = 0; i < cards.length; i++) {
            cards[i].classList.remove("col-lg-4");
            cards[i].classList.add("col-lg-3");
        }
    }
    var listfiltersColumn = document.getElementById("listfiltersColumn");
    var listColumn = document.getElementById("listColumn");

    if (listfiltersColumn.style.display === "none") {
        // Filters are currently hidden, show them
        listfiltersColumn.style.display = "block";
        listColumn.classList.remove("col-md-12");
        listColumn.classList.add("col-md-10");

    } else {
        // Filters are currently shown, hide them
        listfiltersColumn.style.display = "none";
        listColumn.classList.remove("col-md-10");
        listColumn.classList.add("col-md-12");
    }
}


function toggleAllAccomodationFilters() {
    var gridfiltersColumn2 = document.getElementById("gridfiltersColumn2");
    var mainColumn = document.getElementById("gridColumn2");

    if (gridfiltersColumn2.style.display === "none") {
        // Filters are currently hidden, show them
        gridfiltersColumn2.style.display = "block";
        gridColumn2.classList.remove("col-md-12");
        gridColumn2.classList.add("col-md-10");
        // You may need to adjust the number of cards displayed depending on your requirements
        var cards = document.getElementsByClassName("m2card");
        for (var i = 0; i < cards.length; i++) {
            cards[i].classList.remove("col-lg-3");
            cards[i].classList.add("col-lg-4");
        }
    } else {
        // Filters are currently shown, hide them
        gridfiltersColumn2.style.display = "none";
        gridColumn2.classList.remove("col-md-10");
        gridColumn2.classList.add("col-md-12");
        var cards = document.getElementsByClassName("m2card");
        for (var i = 0; i < cards.length; i++) {
            cards[i].classList.remove("col-lg-4");
            cards[i].classList.add("col-lg-3");
        }
    }
    var listfiltersColumn = document.getElementById("listfiltersColumn2");
    var listColumn = document.getElementById("listColumn2");

    if (listfiltersColumn.style.display === "none") {
        // Filters are currently hidden, show them
        listfiltersColumn.style.display = "block";
        listColumn.classList.remove("col-md-12");
        listColumn.classList.add("col-md-10");

    } else {
        // Filters are currently shown, hide them
        listfiltersColumn.style.display = "none";
        listColumn.classList.remove("col-md-10");
        listColumn.classList.add("col-md-12");
    }
}



function accToggleGridFilters() {
    var gridfiltersColumn = document.getElementById("gridfiltersColumn");
    var mainColumn = document.getElementById("gridColumn");

    if (gridfiltersColumn.style.display === "none") {
        // Filters are currently hidden, show them
        gridfiltersColumn.style.display = "block";
        gridColumn.classList.remove("col-sm-12");
        gridColumn.classList.add("col-sm-10");
        // You may need to adjust the number of cards displayed depending on your requirements
        var cards = document.getElementsByClassName("mcard");
        for (var i = 0; i < cards.length; i++) {
            cards[i].classList.remove("col-lg-3");
            cards[i].classList.add("col-lg-4");
        }
    } else {
        // Filters are currently shown, hide them
        gridfiltersColumn.style.display = "none";
        gridColumn.classList.remove("col-sm-10");
        gridColumn.classList.add("col-sm-12");
        var cards = document.getElementsByClassName("mcard");
        for (var i = 0; i < cards.length; i++) {
            cards[i].classList.remove("col-lg-4");
            cards[i].classList.add("col-lg-3");
        }
    }
}



function accToggleListFilters() {
    var listfiltersColumn = document.getElementById("listfiltersColumn");
    var listColumn = document.getElementById("listColumn");

    if (listfiltersColumn.style.display === "none") {
        // Filters are currently hidden, show them
        listfiltersColumn.style.display = "block";
        listColumn.classList.remove("col-md-12");
        listColumn.classList.add("col-md-10");

    } else {
        // Filters are currently shown, hide them
        listfiltersColumn.style.display = "none";
        listColumn.classList.remove("col-md-10");
        listColumn.classList.add("col-md-12");
    }
}

function accSearchAccomodations() {
    var input = document.getElementById("gridsearch").value.toLowerCase();
    var cards = document.getElementsByClassName("mcard");
    var matchFound = false; // Flag to track if a match is found

    for (var i = 0; i < cards.length; i++) {
        var card = cards[i];
        var title = card.getElementsByClassName("card-title")[0].innerHTML.toLowerCase();
        var card1 = card.getElementsByClassName("card-text")[0].innerHTML.toLowerCase();
        var card2 = card.getElementsByClassName("card-text")[1].innerHTML.toLowerCase();
        var card3 = card.getElementsByClassName("card-text")[2].innerHTML.toLowerCase();
        var card4 = card.getElementsByClassName("card-text")[3].innerHTML.toLowerCase();
        var card5 = card.getElementsByClassName("card-text")[4].innerHTML.toLowerCase();

        if (title.indexOf(input) > -1 || card1.indexOf(input) > -1 || card2.indexOf(input) > -1 || card3.indexOf(input) > -1 || card4.indexOf(input) > -1 || card5.indexOf(input) > -1) {
            card.style.display = "block";
            matchFound = true;
        } else {
            card.style.display = "none";
        }
    }

    // Show "No match found" message if no cards match the search
    var noMatchMessage = document.getElementById("noMatchMessage");
    if (matchFound) {
        noMatchMessage.style.display = "none";
    } else {
        noMatchMessage.style.display = "block";
    }
}

function accSearchAccomodations2() {
    var input = document.getElementById("listsearch").value.toLowerCase();
    var cards = document.getElementById("cardContainer2").getElementsByClassName("card");
    var matchFound = false; // Flag to track if a match is found

    for (var i = 0; i < cards.length; i++) {
        var card = cards[i];
        var title = card.getElementsByClassName("card-title")[0].innerHTML.toLowerCase();
        var card1 = card.getElementsByClassName("card-text")[0].innerHTML.toLowerCase();
        var card2 = card.getElementsByClassName("card-text")[1].innerHTML.toLowerCase();
        var card3 = card.getElementsByClassName("card-text")[2].innerHTML.toLowerCase();
        var card4 = card.getElementsByClassName("card-text")[3].innerHTML.toLowerCase();
        var card5 = card.getElementsByClassName("card-text")[4].innerHTML.toLowerCase();

        if (title.indexOf(input) > -1 || card1.indexOf(input) > -1 || card2.indexOf(input) > -1 || card3.indexOf(input) > -1 || card4.indexOf(input) > -1 || card5.indexOf(input) > -1) {
            card.style.display = "";
            matchFound = true;
        } else {
            card.style.display = "none";
        }
    }

    // Show "No match found" message if no cards match the search
    var noMatchMessage2 = document.getElementById("noMatchMessage2");
    if (matchFound) {
        noMatchMessage2.style.display = "none";
    } else {
        noMatchMessage2.style.display = "block";
    }
}







