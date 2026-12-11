
export {};

namespace StudentDetails {

    export const collegeName: string = "SRGEC";

    export function display(name: string, branch: string): void {
        console.log("Student Name:", name);
        console.log("Branch:", branch);
        console.log("College:", collegeName);
    }
}

StudentDetails.display("Rashmi", "AI & DS");
