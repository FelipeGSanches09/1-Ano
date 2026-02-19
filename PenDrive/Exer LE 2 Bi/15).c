#include <stdio.h>
#include <stdlib.h>

int main(int argc, char *argv[])
{
  int cont, ge, ida;
  float h, soma_I, soma_h, soma_i, m_i_G, m_h_M, m_i_H, por, H, M;
  cont=1;
  soma_h=0;
  soma_i=0;
  por=0;
  H=0;
  M=0;
  while (cont<=5) 
  {
        printf ("Digite o sexo 0-para feminino e 1-para masculino\n");
        scanf ("%i", &ge);
        if (ge!=0 && ge!=1)
        {
           printf ("Por favor digite um genero valido\n");
           cont--;
        }
        else
        {
        printf ("Digite a idade\n");
        scanf ("%i", &ida);
        printf ("Digite a altura em cm\n");
        scanf ("%f", &h);
        soma_I=soma_I+ida;
        if (ge==0)
        {
                  soma_h=soma_h+h;
                  M++;  
        }
        if (ge==1)
        {
                  soma_i=soma_i+ida;
                  H++; 
        }  
  
        if ((ida>=18) && (ida<=35))
        {
                  por=por+1;
        } 
        }  
        cont++;
  }
  m_i_G= soma_I/5;
  m_h_M= soma_h/M;
  m_i_H= soma_i/H;
  printf ("A media da idade do grupo e %f\n", m_i_G);
  printf ("A media da altura das mulheres e %f\n", m_h_M);
  printf ("A media da idade dos homens e %f\n", m_i_H);
  printf ("O percentual das pessoas com idade entre 18 e 35 e %f\n", por);  
  
  system("PAUSE");	
  return 0;
}
