#include<iostream>
using namespace std;
string price(string month,int days);//prototypr
main(){
    string month,result; //declare
    int days;
    cout<<"Enter the month (May,June,August,Septmebe,October): ";
    cin>>month;
    cout<<"Enter the numbe of stays : ";
    cin>>days;
    result=price(month,days);//function callimg
    cout<<result;
}
string price(string month,int days)
{
    float studio,apartment;//definition
     
    if((month=="May" || month =="October")){
        
             studio=50*days;
             apartment=65*days;
             if(days>7){
            studio=studio-(0.05*studio);
              }
         if(days>14){
             studio=studio-(0.3*days);
              apartment=apartment-(0.1*apartment);
            }
        
    } 
      if(month=="June" || month =="September"){
       studio=(75.20)*days;
       apartment=(68.70)*days;
        if(days>14){    
             studio=studio-(0.2*studio);
              apartment=apartment-(0.1*apartment);
        }
        
    } 
      if(month=="July" || month =="August"){
        studio=(76)*days;
        apartment=(77)*days;
        if(days>14)
        {
             apartment=apartment-(0.1*apartment);
        }
    } 
    return "Apartment : "+to_string(apartment)+"$.\nStudio :  " + to_string(studio)+" $.";

}
