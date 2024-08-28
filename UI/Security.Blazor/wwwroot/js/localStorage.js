function setActive(activeTab) {
    var personalTab = document.getElementById("personal-tab");
    var schoolTab = document.getElementById("school-tab");

    if (activeTab === "personal") {
        personalTab.classList.add("active");
        personalTab.setAttribute("aria-selected", "true");
        personalTab.querySelector("button").classList.add("btn-primary");
        personalTab.querySelector("button").classList.remove("btn-outline-primary");

        schoolTab.classList.remove("active");
        schoolTab.setAttribute("aria-selected", "false");
        schoolTab.querySelector("button").classList.remove("btn-primary");
        schoolTab.querySelector("button").classList.add("btn-outline-primary");
    } else if (activeTab === "school") {
        schoolTab.classList.add("active");
        schoolTab.setAttribute("aria-selected", "true");
        schoolTab.querySelector("button").classList.add("btn-primary");
        schoolTab.querySelector("button").classList.remove("btn-outline-primary");

        personalTab.classList.remove("active");
        personalTab.setAttribute("aria-selected", "false");
        personalTab.querySelector("button").classList.remove("btn-primary");
        personalTab.querySelector("button").classList.add("btn-outline-primary");
    }
}
