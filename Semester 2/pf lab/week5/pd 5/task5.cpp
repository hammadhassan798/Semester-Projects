#include <iostream>
using namespace std;
string registration(string num);                           //prototypes
string registration2(string num2);
string registration3(string num3);
string check(string first);
void printhead();
int input(string );
string slip;                                      //declaring a global variable because we need it in different section 
int main(){
    string name1,name2,name3;
    string num,num2,num3;
    string state;
    int in,in2,in3;
    string reg2,reg3;
    string first;
    string second;
    string third;

    printhead();
     first=check(first);                        //calling a function
     if(first=="1111")
     {                                               //condition for regustration
         cout<<"Enter the provided unique string here : ";
         cin>>num;
         cout<<endl;
         state=registration(num);
         cout<< state<<endl;
         if(slip=="Congratulations ! you are selected.")
         {
            in=input(name1);
            cout<<in<<endl;
         }
     }
     if(first=="2222")
     {
         cout<<"Enter the provided unique string here : ";
         cin>>num2;
         reg2=registration2(num2);
         cout<<reg2<<endl;
         if(slip=="Congratulations ! you are selected.")
         {
            in2=input(name2);
            cout<<in2<<endl;
         }
     }
     if(first=="3333")
     {
           cout<<"Enter the provided unique string here : ";
           cin>>num3;
           reg3=registration3(num3);
           cout<<reg3<<endl;
           if(slip=="Congratulations ! you are selected.")
          {
             in3=input(name3);
            cout<<in3<<endl;
          }
     }
        return 0;
   
}














void printhead()
{
    cout<<R"(  
                  .........................................................................................................
                  .                                                                                                        .
                  .        ..                                   ..           ..                           ::::::           .
                  .        ..                                   .. :       : ..                         ::      ::         .
                  .        ..                                   ..   :   :   ..                       ::         ::        .
                  .        ..                                   ..     :     ..                       ::                   .                  
                  .        ..                                   ..           ..                          :: ::             .
                  .        ..                                   ..           ..                      ::        ::          .            
                  .        ::::::::::::                         ..           ..                       ::       ::          .
                  .                                                                                     :: :: ::           .
                  .                                                                                                        .
                  .......................................................................................................... 
                       
                       
                        )"<<endl;
}
string registration(string num)                    //for first person 
{
    
    if (num=="12345")
    {
         slip="Congratulations ! you are registered in UET .";
        return slip ;
    }
    else 
    {
         slip="You are not registered yet .";
        return slip;
    }
}


string registration2(string num2)                //for second person 
{
    if (num2=="54321")
    {
         slip="Congratulations ! you are registered in UET .";
        return slip ;
    }
    else 
    {
         slip="You are not registered yet .";
        return slip;
    }
}


string registration3(string num3)
{                                   //for third person 
    if (num3=="15101520")
    {
         slip="Congratulations ! you are registered in UET .";
        return slip ;
    }
    else 
    {
         slip="You are not registered yet .";
        return slip;
    }

}                                           //taking input 
int input(string name1)
{
   
        cout<<"Enter Student name : ";
        cin>>name1;
        return 0;
}
string check(string first)                    //for initial investigation 
{
    cout<<"Enter the initial key : ";
    cin>>first;
    return first;
}