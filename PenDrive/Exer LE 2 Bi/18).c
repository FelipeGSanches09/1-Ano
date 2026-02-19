#include <stdio.h>
#include <stdlib.h>

int main(int argc, char *argv[]) {
       unsigned long int n, cont2, soma, cont1;
n= 2;
cont1=0;
    while (cont1 < 5) { 
        soma = 0;

        for (cont2 = 1; cont2 <= n / 2; cont2++) {
            if (n % cont2 == 0) {
                soma += cont2;
            }
        }

        if (soma == n) {
            printf("%lu e um numero perfeito\n", n);
            cont1++;
        }

        n++;
    }

    return 0;
}
