export {};
var StudentDetails;
(function (StudentDetails) {
    StudentDetails.collegeName = "SRGEC";
    function display(name, branch) {
        console.log("Student Name:", name);
        console.log("Branch:", branch);
        console.log("College:", StudentDetails.collegeName);
    }
    StudentDetails.display = display;
})(StudentDetails || (StudentDetails = {}));
StudentDetails.display("Rashmi", "AI & DS");
//# sourceMappingURL=task-15-namespace.js.map