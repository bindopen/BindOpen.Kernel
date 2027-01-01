import { ScriptwordDto } from "../../../scoping/script/ScriptwordDto";
import { BdoExpressionKind } from "./BdoExpressionKind";

export interface ExpressionDto {
    id: string;
    text: string;
    kind: BdoExpressionKind;
    word: ScriptwordDto;
}
