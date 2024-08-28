function MyPrayerTimingFilters() {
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
        listColumn.classList.remove("col-sm-12");
        listColumn.classList.add("col-sm-10");

    } else {
        // Filters are currently shown, hide them
        listfiltersColumn.style.display = "none";
        listColumn.classList.remove("col-sm-10");
        listColumn.classList.add("col-sm-12");
    }

}


   
function AllPrayerTimingFilters() {
            var gridfiltersColumn2 = document.getElementById("gridfiltersColumn2");
            var mainColumn1 = document.getElementById("gridColumn2");

            if (gridfiltersColumn2.style.display === "none") {
                // Filters are currently hidden, show them
                gridfiltersColumn2.style.display = "block";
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
                gridfiltersColumn2.style.display = "none";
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


        function ptToggleListFilters() {
            var listfiltersColumn = document.getElementById("listfiltersColumn");
            var listColumn = document.getElementById("listColumn");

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


        function ptToggleListFilters2() {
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


        function ptSearchMasjidsTodayGrid() {
            var input = document.getElementById("gridsearchtoday").value.toLowerCase();
            var cards = document.getElementsByClassName("mcardtoday");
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
                var card8 = card.getElementsByClassName("card-text")[7].innerHTML.toLowerCase();
                var card9 = card.getElementsByClassName("card-text")[8].innerHTML.toLowerCase();
                var card10 = card.getElementsByClassName("card-text")[9].innerHTML.toLowerCase();
                var card11 = card.getElementsByClassName("card-text")[10].innerHTML.toLowerCase();
                var card12 = card.getElementsByClassName("card-text")[11].innerHTML.toLowerCase();
                var card13 = card.getElementsByClassName("card-text")[12].innerHTML.toLowerCase();

                if (title.fOf(input) > -1 || card1.indexOf(input) > -1 || card2.indexOf(input) > -1 || card3.indexOf(input) > -1 || card4.indexOf(input) > -1 || card5.indexOf(input) > -1 || card6.indexOf(input) > -1 || card7.indexOf(input) > -1 || card8.indexOf(input) > -1 || card9.indexOf(input) > -1 || card10.indexOf(input) > -1 || card11.indexOf(input) > -1 || card12.indexOf(input) > -1 || card13.indexOf(input) > -1) {
                    card.style.display = "block";
                    matchFound = true;
                } else {
                    card.style.display = "none";
                }
            }

            // Show "No match found" message if no cards match the search
            var noMatchMessage = document.getElementById("noMatchMessageTodayGrid");
            if (matchFound) {
                noMatchMessage.style.display = "none";
            } else {
                noMatchMessage.style.display = "block";
            }
        }


        function ptSearchMasjidsJummaGrid() {
            var input = document.getElementById("gridsearchjumma").value.toLowerCase();
            var cards = document.getElementsByClassName("mcardjumma");
            var matchFound = false; // Flag to track if a match is found

            for (var i = 0; i < cards.length; i++) {
                var card = cards[i];
                var title = card.getElementsByClassName("card-title")[0].innerHTML.toLowerCase();
                var card1 = card.getElementsByClassName("card-text")[0].innerHTML.toLowerCase();
                var card2 = card.getElementsByClassName("card-text")[1].innerHTML.toLowerCase();
                var card3 = card.getElementsByClassName("card-text")[2].innerHTML.toLowerCase();

                if (title.indexOf(input) > -1 || card1.indexOf(input) > -1 || card2.indexOf(input) > -1 || card3.indexOf(input) > -1) {
                    card.style.display = "block";
                    matchFound = true;
                } else {
                    card.style.display = "none";
                }
            }

            // Show "No match found" message if no cards match the search
            var noMatchMessage = document.getElementById("noMatchMessageJummaGrid");
            if (matchFound) {
                noMatchMessage.style.display = "none";
            } else {
                noMatchMessage.style.display = "block";
            }
        }


        function ptSearchMasjidsTodayGrid2() {
            var input = document.getElementById("gridsearchtoday2").value.toLowerCase();
            var cards = document.getElementsByClassName("m2cardtoday");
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
                var card8 = card.getElementsByClassName("card-text")[7].innerHTML.toLowerCase();
                var card9 = card.getElementsByClassName("card-text")[8].innerHTML.toLowerCase();
                var card10 = card.getElementsByClassName("card-text")[9].innerHTML.toLowerCase();
                var card11 = card.getElementsByClassName("card-text")[10].innerHTML.toLowerCase();

                if (title.indexOf(input) > -1 || card1.indexOf(input) > -1 || card2.indexOf(input) > -1 || card3.indexOf(input) > -1 || card4.indexOf(input) > -1 || card5.indexOf(input) > -1 || card6.indexOf(input) > -1 || card7.indexOf(input) > -1 || card8.indexOf(input) > -1 || card9.indexOf(input) > -1 || card10.indexOf(input) > -1 || card11.indexOf(input) > -1) {
                    card.style.display = "block";
                    matchFound = true;
                } else {
                    card.style.display = "none";
                }
            }

            // Show "No match found" message if no cards match the search
            var noMatchMessage = document.getElementById("noMatchMessageTodayGrid2");
            if (matchFound) {
                noMatchMessage.style.display = "none";
            } else {
                noMatchMessage.style.display = "block";
            }
        }


        function ptSearchMasjidsJummaGrid2() {
            var input = document.getElementById("gridsearchjumma2").value.toLowerCase();
            var cards = document.getElementsByClassName("m2cardjumma");
            var matchFound = false; // Flag to track if a match is found

            for (var i = 0; i < cards.length; i++) {
                var card = cards[i];
                var title = card.getElementsByClassName("card-title")[0].innerHTML.toLowerCase();
                var card1 = card.getElementsByClassName("card-text")[0].innerHTML.toLowerCase();
                var card2 = card.getElementsByClassName("card-text")[1].innerHTML.toLowerCase();
                var card3 = card.getElementsByClassName("card-text")[2].innerHTML.toLowerCase();

                if (title.indexOf(input) > -1 || card1.indexOf(input) > -1 || card2.indexOf(input) > -1 || card3.indexOf(input) > -1) {
                    card.style.display = "block";
                    matchFound = true;
                } else {
                    card.style.display = "none";
                }
            }

            // Show "No match found" message if no cards match the search
            var noMatchMessage = document.getElementById("noMatchMessageJummaGrid2");
            if (matchFound) {
                noMatchMessage.style.display = "none";
            } else {
                noMatchMessage.style.display = "block";
            }
        }

  

        function ptSearchMasjidsTodayList() {
            var input = document.getElementById("listsearchtoday").value.toLowerCase();
            var cards = document.getElementById("cardContainerListToday").getElementsByClassName("card");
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
                var card8 = card.getElementsByClassName("card-text")[7].innerHTML.toLowerCase();
                var card9 = card.getElementsByClassName("card-text")[8].innerHTML.toLowerCase();
                var card10 = card.getElementsByClassName("card-text")[9].innerHTML.toLowerCase();
                var card11 = card.getElementsByClassName("card-text")[10].innerHTML.toLowerCase();
                var card12 = card.getElementsByClassName("card-text")[11].innerHTML.toLowerCase();
                var card13 = card.getElementsByClassName("card-text")[12].innerHTML.toLowerCase();

                if (title.indexOf(input) > -1 || card1.indexOf(input) > -1 || card2.indexOf(input) > -1 || card3.indexOf(input) > -1 || card4.indexOf(input) > -1 || card5.indexOf(input) > -1 || card6.indexOf(input) > -1 || card7.indexOf(input) > -1 || card8.indexOf(input) > -1 || card9.indexOf(input) > -1 || card10.indexOf(input) > -1 || card11.indexOf(input) > -1 || card12.indexOf(input) > -1 || card13.indexOf(input) > -1) {
                    card.style.display = "";
                    matchFound = true;
                } else {
                    card.style.display = "none";
                }
            }

            // Show "No match found" message if no cards match the search
            var noMatchMessage2 = document.getElementById("noMatchMessageTodayList");
            if (matchFound) {
                noMatchMessage2.style.display = "none";
            } else {
                noMatchMessage2.style.display = "block";
            }
        }


        function ptSearchMasjidsJummaList() {
            var input = document.getElementById("listsearchjumma").value.toLowerCase();
            var cards = document.getElementById("cardContainerListJumma").getElementsByClassName("card");
            var matchFound = false; // Flag to track if a match is found

            for (var i = 0; i < cards.length; i++) {
                var card = cards[i];
                var title = card.getElementsByClassName("card-title")[0].innerHTML.toLowerCase();
                var card1 = card.getElementsByClassName("card-text")[0].innerHTML.toLowerCase();
                var card2 = card.getElementsByClassName("card-text")[1].innerHTML.toLowerCase();
                var card3 = card.getElementsByClassName("card-text")[2].innerHTML.toLowerCase();

                if (title.indexOf(input) > -1 || card1.indexOf(input) > -1 || card2.indexOf(input) > -1 || card3.indexOf(input) > -1) {
                    card.style.display = "";
                    matchFound = true;
                } else {
                    card.style.display = "none";
                }
            }

            // Show "No match found" message if no cards match the search
            var noMatchMessage2 = document.getElementById("noMatchMessageJummaList");
            if (matchFound) {
                noMatchMessage2.style.display = "none";
            } else {
                noMatchMessage2.style.display = "block";
            }
        }


        function ptSearchMasjidsTodayList2() {
            var input = document.getElementById("listsearchtoday2").value.toLowerCase();
            var cards = document.getElementById("cardContainerListToday2").getElementsByClassName("card");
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
                var card8 = card.getElementsByClassName("card-text")[7].innerHTML.toLowerCase();
                var card9 = card.getElementsByClassName("card-text")[8].innerHTML.toLowerCase();
                var card10 = card.getElementsByClassName("card-text")[9].innerHTML.toLowerCase();
                var card11 = card.getElementsByClassName("card-text")[10].innerHTML.toLowerCase();
                var card12 = card.getElementsByClassName("card-text")[11].innerHTML.toLowerCase();
                var card13 = card.getElementsByClassName("card-text")[12].innerHTML.toLowerCase();

                if (title.indexOf(input) > -1 || card1.indexOf(input) > -1 || card2.indexOf(input) > -1 || card3.indexOf(input) > -1 || card4.indexOf(input) > -1 || card5.indexOf(input) > -1 || card6.indexOf(input) > -1 || card7.indexOf(input) > -1 || card8.indexOf(input) > -1 || card9.indexOf(input) > -1 || card10.indexOf(input) > -1 || card11.indexOf(input) > -1 || card12.indexOf(input) > -1 || card13.indexOf(input) > -1) {
                    card.style.display = "";
                    matchFound = true;
                } else {
                    card.style.display = "none";
                }
            }

            // Show "No match found" message if no cards match the search
            var noMatchMessage2 = document.getElementById("noMatchMessageTodayList2");
            if (matchFound) {
                noMatchMessage2.style.display = "none";
            } else {
                noMatchMessage2.style.display = "block";
            }
        }

   
        function ptSearchMasjidsJummaList2() {
            var input = document.getElementById("listsearchjumma2").value.toLowerCase();
            var cards = document.getElementById("cardContainerListJumma2").getElementsByClassName("card");
            var matchFound = false; // Flag to track if a match is found

            for (var i = 0; i < cards.length; i++) {
                var card = cards[i];
                var title = card.getElementsByClassName("card-title")[0].innerHTML.toLowerCase();
                var card1 = card.getElementsByClassName("card-text")[0].innerHTML.toLowerCase();
                var card2 = card.getElementsByClassName("card-text")[1].innerHTML.toLowerCase();
                var card3 = card.getElementsByClassName("card-text")[2].innerHTML.toLowerCase();

                if (title.indexOf(input) > -1 || card1.indexOf(input) > -1 || card2.indexOf(input) > -1 || card3.indexOf(input) > -1) {
                    card.style.display = "";
                    matchFound = true;
                } else {
                    card.style.display = "none";
                }
            }

            // Show "No match found" message if no cards match the search
            var noMatchMessage2 = document.getElementById("noMatchMessageJumma2");
            if (matchFound) {
                noMatchMessage2.style.display = "none";
            } else {
                noMatchMessage2.style.display = "block";
            }
        }
