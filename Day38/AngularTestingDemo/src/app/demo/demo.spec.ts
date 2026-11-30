import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Demo } from './demo';

describe('Demo', () => {
  let component: Demo;
  let fixture: ComponentFixture<Demo>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Demo],
    }).compileComponents();

    fixture = TestBed.createComponent(Demo);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it("should render name",() =>{
    expect(component.name).toBe('Devadharshini');
  });

  // it('should render is not equal',() =>{
  //   expect(component.name).not.toBe('Devadharshini');
  // });

  it('should match to object value',()=>{
    expect(component.data).toEqual(
      [
    {id:1 , name : 'Angular'},
    {id:2 , name : 'Typescript'}
  ]
    );
  });

  // it('should match to object value',()=>{
  //   expect(component.data).not.toEqual(
  //     [
  //   {id:1 , name : 'Angular'},
  //   {id:2 , name : 'Typescript'}
  // ]
  //   );
  // });


});
