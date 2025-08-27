#include<iostream>
#include<cmath>
using namespace std;
float deter( float x, float y,float z); //prototype
// int compare(int root1,int root2);
main(){
    float a,b,c;
     float numerator;
     float deno;
     float numerator2;
    float discriminent;
    float root1,root2;
    cout<<"Enter the value of a: ";
    cin>>a;
    cout<<"Enter the value of b : ";
    cin>>b;
    cout<<"Enter the value of c : ";
    cin>>c;
    discriminent=deter(a,b,c);     //calling a function
     if (discriminent==0)
    {
         root1=-b/2*a;
            root2=root1;
             cout<<"Solution x : "<<root1<<" and"<<root2; 
         
    }
    if(discriminent>0){
         numerator =((-b+(sqrt(discriminent))));
            deno=2*a;
            root1=numerator/deno;
            numerator2=((-b-(sqrt(discriminent))));
         root2=numerator2/deno;
         cout<<"Solution x : "<<root1<<" and"<<root2; 
    }
    if(discriminent<0)
    {
            root1=sqrt(-discriminent)/2*a;
             root2=sqrt(-discriminent)/2*a;
              cout<<"Complex solutions : x= "<<-b/2*a<<"+ i  "<<root1<<"and"<<-b/2*a<<"- i  "<<root2;

 }
}
float deter( float x, float y,float z)
  {
    float detarminant;
    detarminant=(y*y)-(4*x*z);
    return detarminant;
  }
// int compare(int root1,int root2,)
// {
    
//     if (detarminant==0)
//     {
//          root1=-y+sqrt(detarminant);
//          root2=-y-sqrt(detarminant);
//          cout<<"Solution x : "<<root1<<" and"<<root2; 
//     }
//     if(detarminant<0){
//             root1=-b/2a;
//             root2=root1;
//              cout<<"Solution x : "<<root1<<" and"<<root2; 
//     }
//     if(detarminant>0)
//     {
//             root1=(-b/2a)+ sqrt(-1)*sqrt(-detarminant);
//              root2=(-b/2a)- sqrt(-1)*sqrt(-detarminant);
//               cout<<"Solution x : "<<root1<<" and"<<root2; 
//     }
// }

