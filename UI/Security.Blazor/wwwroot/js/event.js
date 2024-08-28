
function AllfutureEventFilters() {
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


    
function RegisterEventFilters() {
            var gridfiltersColumn = document.getElementById("gridfiltersColumn2");
            var mainColumn1 = document.getElementById("gridColumn2");

            if (gridfiltersColumn.style.display === "none") {
                // Filters are currently hidden, show them
                gridfiltersColumn.style.display = "block";
                gridColumn2.classList.remove("col-sm-12");
                gridColumn2.classList.add("col-sm-10");
                // You may need to adjust the number of cards displayed depending on your requirements
                var card = document.getElementsByClassName("m2card");
                for (var i = 0; i < card.length; i++) {
                    card[i].classList.remove("col-lg-3");
                    card[i].classList.add("col-lg-4");
                }
            } else {
                // Filters are currently shown, hide them
                gridfiltersColumn.style.display = "none";
                gridColumn2.classList.remove("col-sm-10");
                gridColumn2.classList.add("col-sm-12");
                var card = document.getElementsByClassName("m2card");
                for (var i = 0; i < card.length; i++) {
                    card[i].classList.remove("col-lg-4");
                    card[i].classList.add("col-lg-3");
                }
    }

    var listfiltersColumn = document.getElementById("listfiltersColumn2");
    var listColumn = document.getElementById("listColumn2");

    if (listfiltersColumn.style.display === "none") {
        // Filters are currently hidden, show them
        listfiltersColumn.style.display = "block";
        listColumn.classList.remove("col-sm-12");
        listColumn.classList.add("col-sm-10");

    } else {
        // Filters are currently shown, hide them
        listfiltersColumn.style.display = "none";
        listColumn.classList.remove("col-sm-10");
        listColumn.classList.add("col-sm-12");
    }
        }
 
function SaveEventFilters() {
            var gridfiltersColumn = document.getElementById("gridfiltersColumn3");
            var mainColumn1 = document.getElementById("gridColumn3");

            if (gridfiltersColumn.style.display === "none") {
                // Filters are currently hidden, show them
                gridfiltersColumn.style.display = "block";
                gridColumn3.classList.remove("col-sm-12");
                gridColumn3.classList.add("col-sm-10");
                // You may need to adjust the number of cards displayed depending on your requirements
                var card = document.getElementsByClassName("m3card");
                for (var i = 0; i < card.length; i++) {
                    card[i].classList.remove("col-lg-3");
                    card[i].classList.add("col-lg-4");
                }
            } else {
                // Filters are currently shown, hide them
                gridfiltersColumn.style.display = "none";
                gridColumn3.classList.remove("col-sm-10");
                gridColumn3.classList.add("col-sm-12");
                var card = document.getElementsByClassName("m3card");
                for (var i = 0; i < card.length; i++) {
                    card[i].classList.remove("col-lg-4");
                    card[i].classList.add("col-lg-3");
                }
    }
    var listfiltersColumn = document.getElementById("listfiltersColumn3");
    var listColumn = document.getElementById("listColumn3");

    if (listfiltersColumn.style.display === "none") {
        // Filters are currently hidden, show them
        listfiltersColumn.style.display = "block";
        listColumn.classList.remove("col-sm-12");
        listColumn.classList.add("col-sm-10");

    } else {
        // Filters are currently shown, hide them
        listfiltersColumn.style.display = "none";
        listColumn.classList.remove("col-sm-10");
        listColumn.classList.add("col-sm-12");
    }
        }


function PastEventFilters() {
            var gridfiltersColumn = document.getElementById("gridfiltersColumn4");
            var mainColumn1 = document.getElementById("gridColumn4");

            if (gridfiltersColumn.style.display === "none") {
                // Filters are currently hidden, show them
                gridfiltersColumn.style.display = "block";
                gridColumn4.classList.remove("col-sm-12");
                gridColumn4.classList.add("col-sm-10");
                // You may need to adjust the number of cards displayed depending on your requirements
                var card = document.getElementsByClassName("m4card");
                for (var i = 0; i < card.length; i++) {
                    card[i].classList.remove("col-lg-3");
                    card[i].classList.add("col-lg-4");
                }
            } else {
                // Filters are currently shown, hide them
                gridfiltersColumn.style.display = "none";
                gridColumn4.classList.remove("col-sm-10");
                gridColumn4.classList.add("col-sm-12");
                var card = document.getElementsByClassName("m4card");
                for (var i = 0; i < card.length; i++) {
                    card[i].classList.remove("col-lg-4");
                    card[i].classList.add("col-lg-3");
                }
    }
    var listfiltersColumn = document.getElementById("listfiltersColumn4");
    var listColumn = document.getElementById("listColumn4");

    if (listfiltersColumn.style.display === "none") {
        // Filters are currently hidden, show them
        listfiltersColumn.style.display = "block";
        listColumn.classList.remove("col-sm-12");
        listColumn.classList.add("col-sm-10");

    } else {
        // Filters are currently shown, hide them
        listfiltersColumn.style.display = "none";
        listColumn.classList.remove("col-sm-10");
        listColumn.classList.add("col-sm-12");
    }
}


function HostingEventFilters() {
    var gridfiltersColumn = document.getElementById("gridfiltersColumn4");
    var mainColumn1 = document.getElementById("gridColumn4");

    if (gridfiltersColumn.style.display === "none") {
        // Filters are currently hidden, show them
        gridfiltersColumn.style.display = "block";
        gridColumn4.classList.remove("col-sm-12");
        gridColumn4.classList.add("col-sm-10");
        // You may need to adjust the number of cards displayed depending on your requirements
        var card = document.getElementsByClassName("m4card");
        for (var i = 0; i < card.length; i++) {
            card[i].classList.remove("col-lg-3");
            card[i].classList.add("col-lg-4");
        }
    } else {
        // Filters are currently shown, hide them
        gridfiltersColumn.style.display = "none";
        gridColumn4.classList.remove("col-sm-10");
        gridColumn4.classList.add("col-sm-12");
        var card = document.getElementsByClassName("m4card");
        for (var i = 0; i < card.length; i++) {
            card[i].classList.remove("col-lg-4");
            card[i].classList.add("col-lg-3");
        }
    }
    var listfiltersColumn = document.getElementById("listfiltersColumn4");
    var listColumn = document.getElementById("listColumn4");

    if (listfiltersColumn.style.display === "none") {
        // Filters are currently hidden, show them
        listfiltersColumn.style.display = "block";
        listColumn.classList.remove("col-sm-12");
        listColumn.classList.add("col-sm-10");

    } else {
        // Filters are currently shown, hide them
        listfiltersColumn.style.display = "none";
        listColumn.classList.remove("col-sm-10");
        listColumn.classList.add("col-sm-12");
    }
}
  
function evToggleListFilters() {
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
   
        function evToggleListFilters2() {
            var listfiltersColumn = document.getElementById("listfiltersColumn2");
            var listColumn = document.getElementById("listColumn2");

            if (listfiltersColumn.style.display === "none") {
                // Filters are currently hidden, show them
                listfiltersColumn.style.display = "block";
                listColumn.classList.remove("col-sm-12");
                listColumn.classList.add("col-sm-10");

            } else {
                // Filters are currently shown, hide them
                listfiltersColumn.style.display = "none";
                listColumn.classList.remove("col-sm-10");
                listColumn.classList.add("col-sm-12");
            }
        }

        function evToggleListFilters3() {
            var listfiltersColumn = document.getElementById("listfiltersColumn3");
            var listColumn = document.getElementById("listColumn3");

            if (listfiltersColumn.style.display === "none") {
                // Filters are currently hidden, show them
                listfiltersColumn.style.display = "block";
                listColumn.classList.remove("col-sm-12");
                listColumn.classList.add("col-sm-10");

            } else {
                // Filters are currently shown, hide them
                listfiltersColumn.style.display = "none";
                listColumn.classList.remove("col-sm-10");
                listColumn.classList.add("col-sm-12");
            }
        }

        function evToggleListFilters4() {
            var listfiltersColumn = document.getElementById("listfiltersColumn4");
            var listColumn = document.getElementById("listColumn4");

            if (listfiltersColumn.style.display === "none") {
                // Filters are currently hidden, show them
                listfiltersColumn.style.display = "block";
                listColumn.classList.remove("col-sm-12");
                listColumn.classList.add("col-sm-10");

            } else {
                // Filters are currently shown, hide them
                listfiltersColumn.style.display = "none";
                listColumn.classList.remove("col-sm-10");
                listColumn.classList.add("col-sm-12");
            }
        }
    
        function evSearchEventGrid() {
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
                var card6 = card.getElementsByClassName("card-text")[5].innerHTML.toLowerCase();
                var card7 = card.getElementsByClassName("card-text")[6].innerHTML.toLowerCase();

                if (title.indexOf(input) > -1 || card1.indexOf(input) > -1 || card2.indexOf(input) > -1 || card3.indexOf(input) > -1 || card4.indexOf(input) > -1 || card5.indexOf(input) > -1 || card6.indexOf(input) > -1 || card7.indexOf(input) > -1) {
                    card.style.display = "block";
                    matchFound = true;
                } else {
                    card.style.display = "none";
                }
            }

            // Show "No match found" message if no cards match the search
            var noMatchMessage = document.getElementById("noMatchMessageG");
            if (matchFound) {
                noMatchMessage.style.display = "none";
            } else {
                noMatchMessage.style.display = "block";
            }
        }
 
function evSearchEventGrid2() {
            var input = document.getElementById("gridsearch2").value.toLowerCase();
            var cards = document.getElementsByClassName("m2card");
            var matchFound = false; // Flag to track if a match is found

            for (var i = 0; i < cards.length; i++) {
                var card = cards[i];
                var title = card.getElementsByClassName("card-title")[0].innerHTML.toLowerCase();
                var card1 = card.getElementsByClassName("card-text")[0].innerHTML.toLowerCase();
                var card2 = card.getElementsByClassName("card-text")[1].innerHTML.toLowerCase();
                var card3 = card.getElementsByClassName("card-text")[2].innerHTML.toLowerCase();
                var card4 = card.getElementsByClassName("card-text")[3].innerHTML.toLowerCase();
                var card5 = card.getElementsByClassName("card-text")[4].innerHTML.toLowerCase();
                var card6 = card.getElementsByClassName("card-text")[5].innerHTML.toLowerCase();
                var card7 = card.getElementsByClassName("card-text")[6].innerHTML.toLowerCase();

                if (title.indexOf(input) > -1 || card1.indexOf(input) > -1 || card2.indexOf(input) > -1 || card3.indexOf(input) > -1 || card4.indexOf(input) > -1 || card5.indexOf(input) > -1 || card6.indexOf(input) > -1 || card7.indexOf(input) > -1) {
                    card.style.display = "block";
                    matchFound = true;
                } else {
                    card.style.display = "none";
                }
            }

            // Show "No match found" message if no cards match the search
            var noMatchMessage = document.getElementById("noMatchMessageG2");
            if (matchFound) {
                noMatchMessage.style.display = "none";
            } else {
                noMatchMessage.style.display = "block";
            }
        }

  
function evSearchEventGrid3() {
            var input = document.getElementById("gridsearch3").value.toLowerCase();
            var cards = document.getElementsByClassName("m3card");
            var matchFound = false; // Flag to track if a match is found

            for (var i = 0; i < cards.length; i++) {
                var card = cards[i];
                var title = card.getElementsByClassName("card-title")[0].innerHTML.toLowerCase();
                var card1 = card.getElementsByClassName("card-text")[0].innerHTML.toLowerCase();
                var card2 = card.getElementsByClassName("card-text")[1].innerHTML.toLowerCase();
                var card3 = card.getElementsByClassName("card-text")[2].innerHTML.toLowerCase();
                var card4 = card.getElementsByClassName("card-text")[3].innerHTML.toLowerCase();
                var card5 = card.getElementsByClassName("card-text")[4].innerHTML.toLowerCase();
                var card6 = card.getElementsByClassName("card-text")[5].innerHTML.toLowerCase();
                var card7 = card.getElementsByClassName("card-text")[6].innerHTML.toLowerCase();

                if (title.indexOf(input) > -1 || card1.indexOf(input) > -1 || card2.indexOf(input) > -1 || card3.indexOf(input) > -1 || card4.indexOf(input) > -1 || card5.indexOf(input) > -1 || card6.indexOf(input) > -1 || card7.indexOf(input) > -1) {
                    card.style.display = "block";
                    matchFound = true;
                } else {
                    card.style.display = "none";
                }
            }

            // Show "No match found" message if no cards match the search
            var noMatchMessage = document.getElementById("noMatchMessageG3");
            if (matchFound) {
                noMatchMessage.style.display = "none";
            } else {
                noMatchMessage.style.display = "block";
            }
        }

  
function evSearchEventGrid4() {
            var input = document.getElementById("gridsearch4").value.toLowerCase();
            var cards = document.getElementsByClassName("m4card");
            var matchFound = false; // Flag to track if a match is found

            for (var i = 0; i < cards.length; i++) {
                var card = cards[i];
                var title = card.getElementsByClassName("card-title")[0].innerHTML.toLowerCase();
                var card1 = card.getElementsByClassName("card-text")[0].innerHTML.toLowerCase();
                var card2 = card.getElementsByClassName("card-text")[1].innerHTML.toLowerCase();
                var card3 = card.getElementsByClassName("card-text")[2].innerHTML.toLowerCase();
                var card4 = card.getElementsByClassName("card-text")[3].innerHTML.toLowerCase();
                var card5 = card.getElementsByClassName("card-text")[4].innerHTML.toLowerCase();
                var card6 = card.getElementsByClassName("card-text")[5].innerHTML.toLowerCase();
                var card7 = card.getElementsByClassName("card-text")[6].innerHTML.toLowerCase();

                if (title.indexOf(input) > -1 || card1.indexOf(input) > -1 || card2.indexOf(input) > -1 || card3.indexOf(input) > -1 || card4.indexOf(input) > -1 || card5.indexOf(input) > -1 || card6.indexOf(input) > -1 || card7.indexOf(input) > -1) {
                    card.style.display = "block";
                    matchFound = true;
                } else {
                    card.style.display = "none";
                }
            }

            // Show "No match found" message if no cards match the search
            var noMatchMessage = document.getElementById("noMatchMessageG4");
            if (matchFound) {
                noMatchMessage.style.display = "none";
            } else {
                noMatchMessage.style.display = "block";
            }
        }

 

function evSearchEventList() {
            var input = document.getElementById("listsearch").value.toLowerCase();
            var cards = document.getElementById("cardContainerList").getElementsByClassName("card");
            var matchFound = false; // Flag to track if a match is found

            for (var i = 0; i < cards.length; i++) {
                var card = cards[i];
                var title = card.getElementsByClassName("card-title")[0].innerHTML.toLowerCase();
                var card1 = card.getElementsByClassName("card-text")[0].innerHTML.toLowerCase();
                var card2 = card.getElementsByClassName("card-text")[1].innerHTML.toLowerCase();
                var card3 = card.getElementsByClassName("card-text")[2].innerHTML.toLowerCase();
                var card4 = card.getElementsByClassName("card-text")[3].innerHTML.toLowerCase();
                var card5 = card.getElementsByClassName("card-text")[4].innerHTML.toLowerCase();
                var card6 = card.getElementsByClassName("card-text")[5].innerHTML.toLowerCase();
                var card7 = card.getElementsByClassName("card-text")[6].innerHTML.toLowerCase();

                if (title.indexOf(input) > -1 || card1.indexOf(input) > -1 || card2.indexOf(input) > -1 || card3.indexOf(input) > -1 || card4.indexOf(input) > -1 || card5.indexOf(input) > -1 || card6.indexOf(input) > -1 || card7.indexOf(input) > -1) {
                    card.style.display = "";
                    matchFound = true;
                } else {
                    card.style.display = "none";
                }
            }

            // Show "No match found" message if no cards match the search
            var noMatchMessage2 = document.getElementById("noMatchMessageL");
            if (matchFound) {
                noMatchMessage2.style.display = "none";
            } else {
                noMatchMessage2.style.display = "block";
            }
        }



function evSearchEventList2() {
            var input = document.getElementById("listsearch2").value.toLowerCase();
            var cards = document.getElementById("cardContainerList2").getElementsByClassName("card");
            var matchFound = false; // Flag to track if a match is found

            for (var i = 0; i < cards.length; i++) {
                var card = cards[i];
                var title = card.getElementsByClassName("card-title")[0].innerHTML.toLowerCase();
                var card1 = card.getElementsByClassName("card-text")[0].innerHTML.toLowerCase();
                var card2 = card.getElementsByClassName("card-text")[1].innerHTML.toLowerCase();
                var card3 = card.getElementsByClassName("card-text")[2].innerHTML.toLowerCase();
                var card4 = card.getElementsByClassName("card-text")[3].innerHTML.toLowerCase();
                var card5 = card.getElementsByClassName("card-text")[4].innerHTML.toLowerCase();
                var card6 = card.getElementsByClassName("card-text")[5].innerHTML.toLowerCase();
                var card7 = card.getElementsByClassName("card-text")[6].innerHTML.toLowerCase();

                if (title.indexOf(input) > -1 || card1.indexOf(input) > -1 || card2.indexOf(input) > -1 || card3.indexOf(input) > -1 || card4.indexOf(input) > -1 || card5.indexOf(input) > -1 || card6.indexOf(input) > -1 || card7.indexOf(input) > -1) {
                    card.style.display = "";
                    matchFound = true;
                } else {
                    card.style.display = "none";
                }
            }

            // Show "No match found" message if no cards match the search
            var noMatchMessage2 = document.getElementById("noMatchMessageL2");
            if (matchFound) {
                noMatchMessage2.style.display = "none";
            } else {
                noMatchMessage2.style.display = "block";
            }
        }
  
function evSearchEventList3() {
            var input = document.getElementById("listsearch3").value.toLowerCase();
            var cards = document.getElementById("cardContainerList3").getElementsByClassName("card");
            var matchFound = false; // Flag to track if a match is found

            for (var i = 0; i < cards.length; i++) {
                var card = cards[i];
                var title = card.getElementsByClassName("card-title")[0].innerHTML.toLowerCase();
                var card1 = card.getElementsByClassName("card-text")[0].innerHTML.toLowerCase();
                var card2 = card.getElementsByClassName("card-text")[1].innerHTML.toLowerCase();
                var card3 = card.getElementsByClassName("card-text")[2].innerHTML.toLowerCase();
                var card4 = card.getElementsByClassName("card-text")[3].innerHTML.toLowerCase();
                var card5 = card.getElementsByClassName("card-text")[4].innerHTML.toLowerCase();
                var card6 = card.getElementsByClassName("card-text")[5].innerHTML.toLowerCase();
                var card7 = card.getElementsByClassName("card-text")[6].innerHTML.toLowerCase();

                if (title.indexOf(input) > -1 || card1.indexOf(input) > -1 || card2.indexOf(input) > -1 || card3.indexOf(input) > -1 || card4.indexOf(input) > -1 || card5.indexOf(input) > -1 || card6.indexOf(input) > -1 || card7.indexOf(input) > -1) {
                    card.style.display = "";
                    matchFound = true;
                } else {
                    card.style.display = "none";
                }
            }

            // Show "No match found" message if no cards match the search
            var noMatchMessage2 = document.getElementById("noMatchMessageL3");
            if (matchFound) {
                noMatchMessage2.style.display = "none";
            } else {
                noMatchMessage2.style.display = "block";
            }
        }
  
function evSearchEventList4() {
            var input = document.getElementById("listsearch4").value.toLowerCase();
            var cards = document.getElementById("cardContainerList4").getElementsByClassName("card");
            var matchFound = false; // Flag to track if a match is found

            for (var i = 0; i < cards.length; i++) {
                var card = cards[i];
                var title = card.getElementsByClassName("card-title")[0].innerHTML.toLowerCase();
                var card1 = card.getElementsByClassName("card-text")[0].innerHTML.toLowerCase();
                var card2 = card.getElementsByClassName("card-text")[1].innerHTML.toLowerCase();
                var card3 = card.getElementsByClassName("card-text")[2].innerHTML.toLowerCase();
                var card4 = card.getElementsByClassName("card-text")[3].innerHTML.toLowerCase();
                var card5 = card.getElementsByClassName("card-text")[4].innerHTML.toLowerCase();
                var card6 = card.getElementsByClassName("card-text")[5].innerHTML.toLowerCase();
                var card7 = card.getElementsByClassName("card-text")[6].innerHTML.toLowerCase();

                if (title.indexOf(input) > -1 || card1.indexOf(input) > -1 || card2.indexOf(input) > -1 || card3.indexOf(input) > -1 || card4.indexOf(input) > -1 || card5.indexOf(input) > -1 || card6.indexOf(input) > -1 || card7.indexOf(input) > -1) {
                    card.style.display = "";
                    matchFound = true;
                } else {
                    card.style.display = "none";
                }
            }

            // Show "No match found" message if no cards match the search
            var noMatchMessage2 = document.getElementById("noMatchMessageL4");
            if (matchFound) {
                noMatchMessage2.style.display = "none";
            } else {
                noMatchMessage2.style.display = "block";
            }
        }
 