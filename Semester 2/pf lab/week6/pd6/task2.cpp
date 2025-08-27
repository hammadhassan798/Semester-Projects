#include<iostream>
using namespace std;
float calculateAverage(string,float,float,float,float,float);
string calculateGrade(float average);

main(){
    string name,grade;
    float marksBiology,makrsMath,marksChemistry,marksEnglish,marksSocialScience;
    float average;
    cout<<"Enter student name : ";
    cin>>name;
    cout<<"Enter marks for math  : ";
    cin>>makrsMath;
    cout<<"Enter marks for chemistry : ";
    cin>>marksChemistry;
    cout<<"Enter marks for English  : ";
    cin>>marksEnglish;
     cout<<"Enter marks for biology : ";
    cin>>marksBiology;
    cout<<"Enter marks for social science  : ";
    cin>>marksSocialScience;
    average=calculateAverage(name,marksEnglish,makrsMath,marksChemistry,marksSocialScience,marksBiology);
     grade=calculateGrade( average);
    cout<<"Student Name: "<<name<<endl;
    cout<<"Percentage : "<<average<< " % "<<endl;
    cout<<"Grade : "<<grade;
   
}
float calculateAverage(string student,float marksEnglish,float makrsMath,float marksChemistry,float marksSocialScience,float marksBiology)
{
    float totalMarks;
    totalMarks=marksBiology+marksChemistry+marksEnglish+marksSocialScience+makrsMath;
    float perc;
    perc =(totalMarks/500)*100;
   return perc;

}
string calculateGrade(float average)
{
    string grade;
    if(average>=90 && average<=100)
    {
        grade="A+";
    }
    else if(average>=80 && average<=90)
    {
        grade="A";
    }
    else if(average>=70 && average<=80)
    {
        grade="B+";
    }
    else if(average>=60 && average<=70)
    {
        grade="B";
    }
    else if(average>=50 && average<=60)
    {
        grade="C";
    }
    else if(average>=40 && average<=50)
    {
        grade="D";
    }
    else 
    {
        grade="F";

    }
    return grade;
}