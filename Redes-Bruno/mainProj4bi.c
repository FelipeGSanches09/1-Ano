#include <stdio.h>
#include <stdlib.h>
#include <string.h>

#define MAX 100
#define QTD 5

void cabecalho() {
    printf("=============================================\n");
    printf("  CHECKLIST DE INTEGRIDADE DA ABÓBORA \n");
    printf("=============================================\n\n");
}

int somaCaracteres(char texto[]) {
    int soma = 0, i = 0;
    while (texto[i] != '\0') {
        soma = soma + texto[i];
        i = i + 1;
    }
    return soma;
}

void ler(char itens[][MAX], int tamanho) {
    int i, j;
    char c;
    for (i = 0; i < tamanho; i = i + 1) {
        printf("Digite o nome do item %d: ", i + 1);
        j = 0;
        while (1) {
            c = getchar();
            if (c == '\n') {
                itens[i][j] = '\0';
                break;
            }
            itens[i][j] = c;
            j = j + 1;
            if (j >= MAX - 1) {
                itens[i][j] = '\0';
                break;
            }
        }
    }
}

void Checksums(char itens[][MAX], int checksums[], int tamanho) {
    int i;
    for (i = 0; i < tamanho; i = i + 1) {
        checksums[i] = somaCaracteres(itens[i]);
    }
}

void Integridade(char itens[][MAX], int checksumsOriginais[], int tamanho) {
    int i, somaAtual;
    printf("\n Verificando integridade dos itens...\n\n");

    for (i = 0; i < tamanho; i = i + 1) {
        somaAtual = somaCaracteres(itens[i]);
        if (somaAtual == checksumsOriginais[i]) {
            printf(" Item '%s' esta integro! ??\n", itens[i]);
        } else {
            printf(" ALERTA: '%s' foi corrompido! \n", itens[i]);
        }
    }
}

void alterar(char itens[][MAX], int tamanho) {
    int pos, i;
    char c;
    printf("\nEscolha o item que deseja corromper (1 a %d): ", tamanho);
    scanf("%d", &pos);
    getchar();

    if (pos < 1 || pos > tamanho) {
        printf("Opcao invalida! \n");
        return;
    }

    printf("Digite o novo valor corrompido: ");
    i = 0;
    while (1) {
        c = getchar();
        if (c == '\n') {
            itens[pos - 1][i] = '\0';
            return;
        }
        itens[pos - 1][i] = c;
        i = i + 1;
        if (i >= MAX - 1) {
            itens[pos - 1][i] = '\0';
            return;
        }
    }
}

int main() {
    char itens[QTD][MAX];
    int checksums[QTD];
    int opcao = 0;

    cabecalho();
    ler(itens, QTD);
    Checksums(itens, checksums, QTD);

    while (opcao != 3) {
        printf("\n===== MENU ASSOMBRADO =====\n");
        printf("1 - Corromper um item \n");
        printf("2 - Verificar integridade \n");
        printf("3 - Encerrar \n");
        printf("Escolha: ");
        scanf("%d", &opcao);
        getchar();

        if (opcao == 1) {
            alterar(itens, QTD);
        } else if (opcao == 2) {
            Integridade(itens, checksums, QTD);
        } else if (opcao == 3) {
            printf("\n Encerrando o Checklist da Abobora... Adeus! \n");
        } else {
            printf("Opcao invalida! Tente novamente.\n");
        }
    }

    return 0;
}
