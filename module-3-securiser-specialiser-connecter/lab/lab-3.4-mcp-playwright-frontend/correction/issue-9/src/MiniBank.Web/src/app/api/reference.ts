/** Une référence découpée pour l'affichage : le préfixe des références générées (VIR-...) est mis en évidence. */
export interface ReferenceParts {
  prefix: string;
  rest: string;
}

const GENERATED_PREFIX = /^VIR-[0-9a-f]+/;

/**
 * Découpe la référence en texte : le gabarit l'affiche par interpolation, jamais comme du HTML,
 * quelle que soit la saisie de l'utilisateur.
 */
export function splitReference(reference: string): ReferenceParts {
  const match = GENERATED_PREFIX.exec(reference);
  return match
    ? { prefix: match[0], rest: reference.slice(match[0].length) }
    : { prefix: '', rest: reference };
}
