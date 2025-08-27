#include<iostream>
using namespace std;           
int disc(string name,float price); //prototype
int main()		//main
        { 
       //initialization
	string value;
	while(true)
   { 
       cout<<"Enter country name: ";
	cin>>value;
	int tickprice;
	cout<<"Enter ticket price in dollars : $";
	cin>>tickprice;
	disc(value,tickprice);
	cout<<endl;
   }
	}
	//funciton defination
	     int disc(string name,float price)
	    {
		float discount;
	       if(name=="Pakistan"|| name== "pakistan")
	        {
		discount=price-(0.05*price);
  		cout<<"final ticket price after discount is : "<<discount;
		}
		if(name=="Ireland"|| name== "ireland")
	        {
		discount=price-(0.1*price);
  		cout<<"final ticket price after discount is : "<<discount;

		}
  		 if(name=="India" || name== "india")
	        {
		discount=price-(0.2*price);
  		cout<<"final ticket price after discount is : "<<discount;

		}
  		 if(name=="England"|| name== "england")
	        {
		discount=price-(0.3*price);
  		cout<<"final ticket price after discount is : "<<discount;

		}	  
		 if(name=="Canada"|| name== "canada")
	       	{
		discount=price-(0.45*price);
  		cout<<"final ticket price after discount is : "<<discount;

		}
	
	}