#include <stdio.h>
#include <stdlib.h>

int main(int argc, char *argv[])
{
  float pop_A, Por_A, A, pop_B, Por_B, B, ano;
  ano=0;
  pop_A= 5000000;
  pop_B=7000000;
  while (A<B)
  {
        Por_A=pop_A*0.03;
        A=pop_A+Por_A;
        pop_A=A;
        
        Por_B=pop_B*0.02;
        B=pop_B+Por_B;
        pop_B=B;
        
        ano++;
  }
  printf ("Em %.2f anos população de A será maior do que B", ano);

  
  system("PAUSE");	
  return 0;
}
