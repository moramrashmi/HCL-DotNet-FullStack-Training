
import { Component, OnInit } from '@angular/core';
import {
  AbstractControl,
  FormArray,
  FormBuilder,
  FormGroup,
  ReactiveFormsModule,
  ValidationErrors,
  ValidatorFn,
  Validators
} from '@angular/forms';

import { CommonModule } from '@angular/common';

import { nameValidator } from '../../validators/name.validator';
import { emailDomainValidator } from '../../validators/email-domain.validator';
import { passwordStrengthValidator } from '../../validators/password-strength.validator';
import { passwordMatchValidator } from '../../validators/password-match.validator';
import { minimumAgeValidator } from '../../validators/minimum-age.validator';
import { usernameValidator } from '../../validators/username.validator';

import { ApplicationService } from '../../services/application';

@Component({
  selector: 'app-job-application-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './job-application-form.html',
  styleUrl: './job-application-form.css'
})
export class JobApplicationForm implements OnInit {

  applicationForm!: FormGroup;
  submitted = false;

  constructor(
    private fb: FormBuilder,
    private applicationService: ApplicationService
  ) {}

  ngOnInit(): void {
    this.createForm();
    this.watchExperienceType();
  }

  createForm(): void {
    this.applicationForm = this.fb.group({

      personalInformation: this.fb.group({
        fullName: ['', [
          Validators.required,
          Validators.minLength(3),
          nameValidator
        ]],
        email: ['', [
          Validators.required,
          Validators.email,
          emailDomainValidator(['gmail.com', 'outlook.com', 'yahoo.com'])
        ]],
        phone: ['', [
          Validators.required,
          Validators.pattern(/^[0-9]{10}$/)
        ]],
        dateOfBirth: ['', [
          Validators.required,
          minimumAgeValidator(18)
        ]],
        gender: ['', Validators.required],
        address: ['', [
          Validators.required,
          Validators.minLength(10)
        ]],
        city: ['', Validators.required],
        pinCode: ['', [
          Validators.required,
          Validators.pattern(/^[0-9]{6}$/)
        ]]
      }),

      educationalInformation: this.fb.group({
        qualification: ['', Validators.required],
        specialization: ['', Validators.required],
        collegeName: ['', Validators.required],
        graduationYear: ['', [
          Validators.required,
          Validators.min(2000),
          Validators.max(new Date().getFullYear() + 6)
        ]],
        percentage: ['', [
          Validators.required,
          Validators.min(0),
          Validators.max(100)
        ]]
      }),

      professionalInformation: this.fb.group({
        jobRole: ['', Validators.required],
        experienceType: ['Fresher', Validators.required],
        yearsOfExperience: [{ value: '', disabled: true }],
        previousCompany: [{ value: '', disabled: true }],
        expectedSalary: ['', [
          Validators.required,
          Validators.min(15000)
        ]],
        preferredLocation: ['', Validators.required],
        noticePeriod: [{ value: '', disabled: true }]
      }),

      accountInformation: this.fb.group({
        username: ['', [
          Validators.required,
          Validators.minLength(5),
          usernameValidator
        ]],
        password: ['', [
          Validators.required,
          passwordStrengthValidator
        ]],
        confirmPassword: ['', Validators.required],
        termsAccepted: [false, Validators.requiredTrue]
      }, {
        validators: passwordMatchValidator
      }),

      skills: this.fb.array(
        [this.createSkill()],
        [
          Validators.minLength(1),
          Validators.maxLength(10),
          this.uniqueSkillNamesValidator()
        ]
      ),

      projects: this.fb.array([])
    });
  }

  get skills(): FormArray {
    return this.applicationForm.get('skills') as FormArray;
  }

  get projects(): FormArray {
    return this.applicationForm.get('projects') as FormArray;
  }

  get personalInformation(): FormGroup {
    return this.applicationForm.get('personalInformation') as FormGroup;
  }

  get educationalInformation(): FormGroup {
    return this.applicationForm.get('educationalInformation') as FormGroup;
  }

  get professionalInformation(): FormGroup {
    return this.applicationForm.get('professionalInformation') as FormGroup;
  }

  get accountInformation(): FormGroup {
    return this.applicationForm.get('accountInformation') as FormGroup;
  }

  // Live form state properties
  get formStatus() {
    return {
      valid: this.applicationForm.valid,
      invalid: this.applicationForm.invalid,
      touched: this.applicationForm.touched,
      untouched: this.applicationForm.untouched,
      dirty: this.applicationForm.dirty,
      pristine: this.applicationForm.pristine,
      errors: this.applicationForm.errors
    };
  }

  createSkill(): FormGroup {
    return this.fb.group({
      skillName: ['', Validators.required],
      proficiency: ['Beginner', Validators.required]
    });
  }

  addSkill(): void {
    if (this.skills.length < 10) {
      this.skills.push(this.createSkill());
      this.skills.updateValueAndValidity();
    }
  }

  removeSkill(index: number): void {
    if (this.skills.length > 1) {
      this.skills.removeAt(index);
      this.skills.updateValueAndValidity();
    }
  }

  uniqueSkillNamesValidator(): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
      const skills = control as FormArray;

      const names = skills.controls
        .map(item =>
          item.get('skillName')?.value?.trim().toLowerCase()
        )
        .filter(name => !!name);

      return new Set(names).size !== names.length
        ? { duplicateSkills: true }
        : null;
    };
  }

  createProject(): FormGroup {
    return this.fb.group({
      projectTitle: ['', Validators.required],
      technologiesUsed: ['', Validators.required],
      projectDescription: ['', [
        Validators.required,
        Validators.minLength(20)
      ]],
      githubUrl: ['', Validators.pattern(/^https:\/\/(www\.)?github\.com\/.+$/)]
    });
  }

  addProject(): void {
    this.projects.push(this.createProject());
  }

  removeProject(index: number): void {
    this.projects.removeAt(index);
  }

  watchExperienceType(): void {
    this.professionalInformation
      .get('experienceType')
      ?.valueChanges.subscribe(type => {

        const years = this.professionalInformation.get('yearsOfExperience');
        const company = this.professionalInformation.get('previousCompany');
        const notice = this.professionalInformation.get('noticePeriod');

        if (type === 'Experienced') {
          years?.enable();
          company?.enable();
          notice?.enable();

          years?.setValidators([
            Validators.required,
            Validators.min(1),
            Validators.max(50)
          ]);

          company?.setValidators(Validators.required);
          notice?.setValidators(Validators.required);

        } else {
          years?.clearValidators();
          company?.clearValidators();
          notice?.clearValidators();

          years?.reset('');
          company?.reset('');
          notice?.reset('');

          years?.disable();
          company?.disable();
          notice?.disable();
        }

        years?.updateValueAndValidity();
        company?.updateValueAndValidity();
        notice?.updateValueAndValidity();
      });
  }

  // Demonstration of setValue()
  loadSampleUsingSetValue(): void {
    this.applicationForm.setValue({
      personalInformation: {
        fullName: 'Rashmi Sri',
        email: 'rashmi@gmail.com',
        phone: '9876543210',
        dateOfBirth: '2003-05-15',
        gender: 'Female',
        address: 'Vijayawada Andhra Pradesh',
        city: 'Vijayawada',
        pinCode: '520001'
      },

      educationalInformation: {
        qualification: 'B.Tech',
        specialization: 'Artificial Intelligence and Data Science',
        collegeName: 'Engineering College',
        graduationYear: 2027,
        percentage: 86
      },

      professionalInformation: {
        jobRole: 'Java Developer',
        experienceType: 'Experienced',
        yearsOfExperience: 1,
        previousCompany: 'ABC Technologies',
        expectedSalary: 30000,
        preferredLocation: 'Hyderabad',
        noticePeriod: 'Immediate'
      },

      accountInformation: {
        username: 'rashmi123',
        password: 'Rashmi@123',
        confirmPassword: 'Rashmi@123',
        termsAccepted: true
      },

      skills: [
        {
          skillName: 'Java',
          proficiency: 'Advanced'
        }
      ],

      projects: [
        {
          projectTitle: 'Job Portal',
          technologiesUsed: 'Angular, TypeScript',
          projectDescription: 'A job application portal developed using Angular reactive forms.',
          githubUrl: 'https://github.com/moramrashmi'
        }
      ]
    });
  }

  // Demonstration of patchValue()
  loadSampleUsingPatchValue(): void {
    this.applicationForm.patchValue({
      personalInformation: {
        fullName: 'Sample Applicant',
        email: 'sample@gmail.com'
      },

      professionalInformation: {
        jobRole: 'Frontend Developer'
      }
    });
  }

  submitApplication(): void {
    this.submitted = true;

    if (this.applicationForm.invalid) {
      this.applicationForm.markAllAsTouched();
      return;
    }

    const formData = this.applicationForm.getRawValue();

    const application = {
      personalInformation: formData.personalInformation,
      educationalInformation: formData.educationalInformation,
      professionalInformation: formData.professionalInformation,
      username: formData.accountInformation.username,
      skills: formData.skills,
      projects: formData.projects
    };

    this.applicationService.addApplication(application);

    alert('Application submitted successfully!');

    this.resetForm();
  }

  resetForm(): void {
    this.applicationForm.reset();

    this.applicationForm.patchValue({
      professionalInformation: {
        experienceType: 'Fresher'
      }
    });

    this.skills.clear();
    this.skills.push(this.createSkill());

    this.projects.clear();

    this.submitted = false;

    this.applicationForm.markAsPristine();
    this.applicationForm.markAsUntouched();
  }
}
