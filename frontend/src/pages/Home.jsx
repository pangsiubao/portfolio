export default function Home() {
  return (
    <>
      <section className="hero">
        <h1>Wie ben ik</h1>
      </section>
      <section className="about" aria-label="Over mij">
        <div className="container about__inner">
          <p className="about__text">
            Ik ben Tine, een software developer uit Den Haag met een liefde voor overzichtelijke code
            en doordachte interfaces. Ik begon met het bouwen van kleine tools in Python en werk
            inmiddels ook met C# en JavaScript. Als ik niet aan het programmeren ben, fiets ik graag
            langs het strand of probeer ik nieuwe recepten uit.
          </p>
          <img
            className="about__photo"
            src="/profielfoto.jpg"
            alt="Foto van Tine Siu"
            width="257"
            height="289"
          />
        </div>
      </section>
    </>
  )
}
