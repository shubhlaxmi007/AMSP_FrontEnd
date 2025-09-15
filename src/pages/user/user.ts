import { HttpClient } from '@angular/common/http';
import { Component, inject, OnInit } from '@angular/core';
import { FormsModule, NgModel } from '@angular/forms';
import { IAppoitment } from '../../app/Models/Appointment.model';
import { Appoitment } from '../../app/Models/Appointment.model';

@Component({
  selector: 'app-user',
  imports: [FormsModule],
  templateUrl: './user.html',
  styleUrl: './user.css'})
export class User implements OnInit {

    startDate: string = '';
  startTime: string = '';
  endDate: string = '';
  endTime: string = '';

  appoitmentList : IAppoitment[] = [] ;

  appoitmentObj : Appoitment = new Appoitment();

  http = inject(HttpClient);

  ngOnInit(): void {
    this.loadAppoitment();
  }

  clearForm() {
  this.appoitmentObj = new Appoitment();
  this.startDate = '';
  this.startTime = '';
  this.endDate = '';
  this.endTime = '';
}

  loadAppoitment(){
        this.http.get<Appoitment[]>("https://localhost:7031/api/AMSP/GetAllAppointment")
      .subscribe((res:any) => {
        this.appoitmentList = res;
      });
  }

  OnSave(){
        this.appoitmentObj.startTime = this.combineDateAndTime(this.startDate, this.startTime);
    this.appoitmentObj.endTime = this.combineDateAndTime(this.endDate, this.endTime);
    const headers = { 'Content-Type': 'application/json' };
    this.http.post<string>("https://localhost:7031/api/AMSP/AddAppointment",this.appoitmentObj,{headers}).subscribe((res:string) => {
      this.loadAppoitment();
      this.clearForm();  
    });
  }

OnUpdate() {
  this.appoitmentObj.startTime = this.combineDateAndTime(this.startDate, this.startTime);
  this.appoitmentObj.endTime = this.combineDateAndTime(this.endDate, this.endTime);

  const headers = { 'Content-Type': 'application/json' };

  this.http.put<string>(
    "https://localhost:7031/api/AMSP/UpdateAppointment",
    this.appoitmentObj,
    {
      headers,
      responseType: 'text' as 'json'  // ✅ Important fix here
    }
  ).subscribe(() => {
    this.loadAppoitment();   // Refresh list
    this.clearForm();        // Clear form
  });
}


    combineDateAndTime(date: string, time: string): string {
    if (!date || !time) return '';
    return new Date(`${date}T${time}`).toISOString();  // Converts to full ISO string
  }

OnDelete(id: number) {
  this.http.delete(
    `https://localhost:7031/api/AMSP/GetAppointment?id=${id}`,
    { responseType: 'text' as 'json' }
  ).subscribe(() => {
    this.appoitmentList = this.appoitmentList.filter(a => a.id !== id);
  });
}


  
  OnEdit(appId:number){
        this.http.get(`https://localhost:7031/api/AMSP/GetAppointment?id=${appId}`)
      .subscribe((res:any) => {
              this.appoitmentObj = res;

      // Optional: if you're splitting date & time for editing the form
      const start = new Date(this.appoitmentObj.startTime);
      const end = new Date(this.appoitmentObj.endTime);

      this.startDate = start.toISOString().slice(0, 10);      // "YYYY-MM-DD"
      this.startTime = start.toISOString().slice(11, 16);     // "HH:mm"

      this.endDate = end.toISOString().slice(0, 10);
      this.endTime = end.toISOString().slice(11, 16);
      });
  }
  }

