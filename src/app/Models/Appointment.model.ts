 export interface IAppoitment{
    id: number
  patientName: string
  startTime: string
  endTime: string
  doctorName: string
}

export class Appoitment{
      id: number
  patientName: string
  startTime: string
  endTime: string
  doctorName: string

  constructor(){
    this.id = 0
    this.patientName = ""
    this.startTime = ""
    this.endTime = ""
    this.doctorName = ""
  }
}