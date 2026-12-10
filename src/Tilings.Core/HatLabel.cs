namespace Tilings {
	// Which kind of metatile a hat was placed by - the paper's colour key. H1 is the one
	// reflected hat in every H metatile; every other hat is unreflected. It lives here,
	// not with HatGenerator, because every BoardTile carries one (Penrose tiles just
	// leave the default).
	public enum HatLabel {
		H1,
		H,
		T,
		P,
		F,
	}
}
