
export interface PersonalInformation {
  fullName: string;
  email: string;
  phone: string;
  dateOfBirth: string;
  gender: string;
  address: string;
  city: string;
  pinCode: string;
}

export interface EducationalInformation {
  qualification: string;
  specialization: string;
  collegeName: string;
  graduationYear: number | null;
  percentage: number | null;
}

export interface ProfessionalInformation {
  jobRole: string;
  experienceType: 'Fresher' | 'Experienced';
  yearsOfExperience: number | null;
  previousCompany: string;
  expectedSalary: number | null;
  preferredLocation: string;
  noticePeriod: string;
}

export interface Skill {
  skillName: string;
  proficiency: 'Beginner' | 'Intermediate' | 'Advanced';
}

export interface Project {
  projectTitle: string;
  technologiesUsed: string;
  projectDescription: string;
  githubUrl: string;
}

export interface AccountInformation {
  username: string;
  password: string;
  confirmPassword: string;
  termsAccepted: boolean;
}

export interface JobApplicationFormData {
  personalInformation: PersonalInformation;
  educationalInformation: EducationalInformation;
  professionalInformation: ProfessionalInformation;
  accountInformation: AccountInformation;
  skills: Skill[];
  projects: Project[];
}

// Stored application – passwords are excluded
export interface JobApplication {
  id: number;
  personalInformation: PersonalInformation;
  educationalInformation: EducationalInformation;
  professionalInformation: ProfessionalInformation;
  username: string;
  skills: Skill[];
  projects: Project[];
  submittedAt: string;
}

