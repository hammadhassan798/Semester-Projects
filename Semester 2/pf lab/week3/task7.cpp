#include<iostream>
using namespace std;
main(){
//declarations
string name;
int adprice;
int childprice;
int adticketsold;
int childticketsold;
//take percentagedonated float in case of donation less than 100 it will show the value as floating point
float percentagedonated;
int totalamount;
int remainingamount;
float donation;
//initializations
cout<<"Enter the movie name:";
cin>>name;
cout<<"Enter the adult ticket price:$";
cin>>adprice;
cout<<"Enter the child ticket price:$";
cin>>childprice;
cout<<"Enter the number of adult tickets sold:";
cin>>adticketsold;
cout<<"Enter the number of child tickets sold:";
cin>>childticketsold;
cout<<"Enter the percentage of the amount to be donated to charity :";
cin>>percentagedonated;
//formulas
totalamount=adprice*adticketsold+childprice*childticketsold;
donation=(percentagedonated/100)*totalamount;
remainingamount=totalamount-donation;
//desire output
cout<<"Movie:"<<name<<endl;
cout<<"Total amount generated from ticket sales:$"<<totalamount<<endl;
cout<<"Donation to charity "<<percentagedonated<<":$"<<donation<<endl;
cout<<"Remaining amount after donation :$"<<remainingamount;
}