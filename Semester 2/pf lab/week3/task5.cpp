#include<iostream>
using namespace std;
main(){
float weight;
string name;
float cal;
cout<<"Enter the name of the person :";
cin>>name;
cout<<"Enter the target weight loss in kilogram :";
cin>>weight;
cal=weight*15;
cout<<name<<" will need "<<cal<<" days to lose "<<weight<< "kg of weight by following the dostor's suggestions";
}