using System.Drawing;

namespace SibinacDesktop.Services;

public sealed class ResultadoDigitalizacao
{
	public Image Imagem { get; set; }

	public string Resolucao { get; set; }

	public string Erro { get; set; }
}
