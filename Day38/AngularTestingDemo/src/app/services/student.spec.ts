import { TestBed } from '@angular/core/testing';
import { StudentService } from './student';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';

describe('StudentService', () => {
  let service: StudentService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [StudentService, provideHttpClient(), provideHttpClientTesting()],
    });

    service = TestBed.inject(StudentService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should return all students', () => {
    const students = service.getStudents();

    expect(students.length).toBe(3);
    expect(students[0].name).toBe('Arun');
  });

  it('should return student count', () => {
    const count = service.getStudentCount();

    expect(count).toBe(3);
  });

  it('should return student name asynchronously', async () => {
    const name = await service.getStudentAsync();

    expect(name).toBe('Arun');
  });

  // promise success test case
  it('should return student when ID exists', async () => {
    const student = await service.getStudentByIdAsync(101);

    expect(student.name).toBe('Arun');
  });

  // promise failure test case
  it('should reject when student does not exist', async () => {
    await expectAsync(service.getStudentByIdAsync(999)).toBeRejectedWith('Student not found');
  });

  // observable test case
  it('should return students using Observable', (done) => {
    service.getStudentsObservable().subscribe((students) => {
      expect(students.length).toBe(3);
      expect(students[0].name).toBe('Arun');

      done();
    });
  });

  it('should fetch students from API', () => {
    const mockUsers = [
      { id: 1, name: 'Leanne Graham' },
      { id: 2, name: 'Ervin Howell' },
    ];

    service.getStudentsFromApi().subscribe((users) => {
      expect(users.length).toBe(2);
      expect(users[0].name).toBe('Leanne Graham');
    });

    const req = httpMock.expectOne('https://jsonplaceholder.typicode.com/users');

    expect(req.request.method).toBe('GET');

    req.flush(mockUsers);
  });
});
