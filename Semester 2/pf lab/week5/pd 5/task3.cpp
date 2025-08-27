#include<iostream>
#include<iomanip>
using namespace std;
float final(float,float);                       //prototypes
float taxprice(float ,string );
int main(){     
  
   //initialization
    string vehicle;
    float itemprice;
    float result;
     float finalprice;
     float a;


     
    cout<<"Enter the vehicle type : ";
    cin>>vehicle;
    cout<<"Enter the item price :$ ";
    cin>>itemprice;
    
    finalprice=taxprice(itemprice,vehicle);           //calling a function 
    a=final(itemprice,finalprice);
    // result=finalprice+a;

    cout<<"The final price of the vehicle of type "<<vehicle<<" after adding the tax is : $"<<a;
    cout<<fixed<<setprecision(2)<<a<<endl;
    return 0;
   
}                                                       //definition
float final(float itemprice,float taxprice)
{
    
    float finalprice;
     finalprice=taxprice+itemprice;
     return finalprice;

}
float taxprice(float itemprice,string type)
{
        float initialprice;
        if(type=="M")
        {
           initialprice=itemprice*(6.0/100);
           return initialprice;
          }
        if(type=="E"){
             initialprice=itemprice *(8.0)/ 100;
             return initialprice;

         }
    if(type=="S"){
      initialprice=itemprice*(10.0/100);
    
        return initialprice;
    }
    if(type=="V"){
     initialprice=itemprice*(12.0/100);
     return initialprice;

    }
    if(type=="T"){
      initialprice=itemprice*(15.0/100);
      return initialprice;
    }
}
