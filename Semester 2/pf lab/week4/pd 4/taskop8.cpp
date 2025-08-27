#include<iostream>
#include<windows.h>
using namespace std;
void printmenu();       									//prototypes
void calculateaggregate(string name,float matricmarks,float intermarks,float ecatmarks);
void comparemarks(string st1,int ecatmarksstd1,string st2,int ecatmarksstd2);
int main(){    									//main function
          string name1,name2;
          int matricmarks,intermarks;
	  int matricmarks2,intermarks2;
          int ecatmarksst1,ecatmarksst2;
		cout<<"Enter first name : ";
		cin>>name1;
		cout<<"Enter matric marks of first : ";
		cin>>matricmarks;
		cout<<"Enter inter marks of first : ";
		cin>>intermarks;
		cout<<"Enter ecat of first student  marks : ";
		cin>>ecatmarksst1;
		cout<<"Enter second name : ";
		cin>>name2;
		cout<<"Enter matric marks of second : ";
		cin>>matricmarks2;
		cout<<"Enter inter marks of second : ";
		cin>>intermarks2;
		
		cout<<"Enter ecat of second student marks : ";
		cin>>ecatmarksst2;





// function calling

		
               printmenu();
		cout<<endl;
   
              calculateaggregate(name1,matricmarks,intermarks,ecatmarksst1);
		cout<<endl;
		calculateaggregate(name2,matricmarks2,intermarks2,ecatmarksst2);
		cout<<endl;
	        comparemarks(name1,ecatmarksst1,name2,ecatmarksst2);
		cout<<endl;

                
		
          }



//function definitions

void calculateaggregate(string name,float matricmarks,float intermarks,float ecatmarks)
  {
     float total;
	int matric=1100;
	int inter=550;
	int ecat=400;
	total=0.3*((intermarks/inter)*100)+0.3*((matricmarks/1100)*100)+0.4*((ecatmarks/ecat)*100);
	cout<<"Your aggregate is : "<<total;
  }






void comparemarks(string st1,int ecatmarksst1,string st2,int ecatmarksst2)
 {
    if(ecatmarksst1<ecatmarksst2)
 	{
	  cout<<"first is : "<<st2;
	}
    if(ecatmarksst1>ecatmarksst2)
 	{
  	cout<<"first is : "<<st1;
      }
}
void printmenu()
          {
        cout<<"University Admission Management System ";
	}
