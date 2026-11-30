import { Component } from '@angular/core';

@Component({
  imports: [],
  selector: 'app-demo',
  styleUrl: './demo.css',
  templateUrl: './demo.html',
})
export class Demo {

  name :string = 'Devadharshini';

  data =[
    {id:1 , name : 'Angular'},
    {id:2 , name : 'Typescript'}
  ];
  
}
